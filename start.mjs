import { execFileSync, execSync, spawn } from 'node:child_process'
import { createHash } from 'node:crypto'
import { realpathSync } from 'node:fs'
import { createServer } from 'node:net'
import { join } from 'node:path'
import { setTimeout as delay } from 'node:timers/promises'
import { fileURLToPath } from 'node:url'

const backend = fileURLToPath(new URL('./GroupOneProject/', import.meta.url))
const frontend = join(backend, 'Frontend', 'frontend')
const project = 'GroupOneProject.csproj'
const services = new Set()
let stopping = false

async function lockWindowsCheckout() {
  if (process.platform !== 'win32') return

  // npm ci replaces node_modules, including native files a running Vite process has open.
  const checkout = realpathSync.native(backend).toLowerCase()
  const key = createHash('sha256').update(checkout).digest('hex')
  const lock = createServer(socket => socket.destroy())
  try {
    await new Promise((resolve, reject) => {
      lock.once('error', reject)
      lock.listen('\\\\.\\pipe\\campus-rewards-' + key, resolve)
    })
  } catch (error) {
    if (error.code === 'EADDRINUSE') {
      throw new Error('Campus Rewards is already starting or running from this folder. Use the original terminal, or press Ctrl+C there before restarting.')
    }
    throw error
  }
  // Windows releases the pipe on exit. The lock itself should not keep the launcher alive.
  lock.unref()
}

function checkTools() {
  const [major, minor] = process.versions.node.split('.').map(Number)
  if (!((major === 20 && minor >= 19) || (major === 22 && minor >= 13) || major >= 24)) {
    throw new Error('This Node.js version is incompatible. See requirements.txt.')
  }
  try {
    execSync('npm --version', { cwd: frontend, stdio: 'pipe', windowsHide: true })
  } catch {
    throw new Error('npm is required. See requirements.txt.')
  }
  const options = { cwd: backend, encoding: 'utf8', stdio: ['ignore', 'pipe', 'pipe'], windowsHide: true }
  let sdk, runtimes
  try {
    sdk = execFileSync('dotnet', ['--version'], options)
    runtimes = execFileSync('dotnet', ['--list-runtimes'], options)
  } catch {
    throw new Error('The .NET SDK is required. See requirements.txt.')
  }
  if (Number.parseInt(sdk, 10) < 8 || !/^Microsoft\.AspNetCore\.App 8\./m.test(runtimes)) {
    throw new Error('An SDK that can build .NET 8 and the ASP.NET Core 8 runtime are required. See requirements.txt.')
  }
}

function probePort(port) {
  return new Promise((resolve, reject) => {
    const probe = createServer()
    probe.once('error', reject)
    probe.listen(port, '127.0.0.1', () => {
      const available = probe.address().port
      probe.close(error => error ? reject(error) : resolve(available))
    })
  })
}

function stop(code) {
  if (stopping) return
  stopping = true
  process.exitCode = code
  for (const child of services) child.kill()
}

function launch(name, command, args, cwd, env) {
  const child = spawn(command, args, { cwd, env, stdio: 'inherit', windowsHide: true })
  services.add(child)
  child.once('error', error => {
    console.error(`Could not start ${name}: ${error.message}`)
    stop(1)
  })
  child.once('exit', (code, signal) => {
    services.delete(child)
    if (stopping) return
    if (code !== 0) console.error(`${name} stopped (${signal ?? code}).`)
    stop(code ?? 1)
  })
}

async function start() {
  await lockWindowsCheckout()
  checkTools()
  const install = { cwd: backend, stdio: 'inherit', windowsHide: true }
  console.log('Restoring backend packages…')
  execFileSync('dotnet', ['restore', project], install)
  console.log('Installing frontend packages from the lockfile…')
  // A fixed shell command also resolves npm.cmd on Windows.
  execSync('npm ci --include=dev --no-audit --no-fund', { ...install, cwd: frontend })
  console.log('Building the API…')
  execFileSync('dotnet', ['build', project, '--no-restore', '--configuration', 'Debug'], install)

  // Port 5000 can already be in use, including by AirPlay on macOS.
  const port = await probePort(5000).catch(error => {
    if (error.code === 'EADDRINUSE' || error.code === 'EACCES') return probePort(0)
    throw error
  })
  const apiUrl = `http://127.0.0.1:${port}`
  const apiEnv = { ...process.env }
  if (!apiEnv.ASPNETCORE_ENVIRONMENT && !apiEnv.DOTNET_ENVIRONMENT) {
    apiEnv.ASPNETCORE_ENVIRONMENT = 'Development'
  }
  process.once('SIGINT', () => stop(0))
  process.once('SIGTERM', () => stop(0))
  console.log(`Starting API at ${apiUrl}…`)
  // Launch the built app directly so shutdown controls the API process itself.
  launch('API', 'dotnet', [join('bin', 'Debug', 'net8.0', 'GroupOneProject.dll'), '--urls', apiUrl], backend, apiEnv)
  const deadline = Date.now() + 60000
  while (!stopping && Date.now() < deadline) {
    try {
      const response = await fetch(apiUrl + '/api/authentication/me', { signal: AbortSignal.timeout(1000), redirect: 'manual' })
      await response.body?.cancel()
      // The session endpoint returns 401 when the API is ready and nobody is signed in.
      if (response.status === 401 && !stopping) {
        console.log('Open the Local address printed by Vite. Press Ctrl+C to stop both servers.')
        launch('Frontend', process.execPath, [join('node_modules', 'vite', 'bin', 'vite.js'), '--host', '127.0.0.1'],
          frontend, { ...process.env, CAMPUS_API_URL: apiUrl })
        return
      }
    } catch (error) {
      if (!(error instanceof TypeError) && error.name !== 'TimeoutError') throw error
    }
    await delay(250)
  }
  if (!stopping) throw new Error('The API did not become ready within 60 seconds. Check its output above.')
}

start().catch(error => {
  console.error(error.message)
  stop(1)
})
