import { useState } from 'react'
import type { FormEvent } from 'react'
import { ArrowRight, ChevronDown, Mail } from 'lucide-react'
import { api, errorText } from './api'
import { Brand } from './ui'
import type { Account } from './types'

const demoAccounts = [
  { label: 'Student', email: 'john@example.com' },
  { label: 'Admin', email: 'volunteers-admin@example.com' },
]

export default function Auth({ onLogin }: { onLogin: (account: Account) => void }) {
  const [register, setRegister] = useState(false)
  const [email, setEmail] = useState('')
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    if (busy) return
    const fields = new FormData(event.currentTarget)
    setBusy(true)
    setError('')
    try {
      if (register) {
        await api('/students/register', 'POST', {
          email: email.trim(), name: fields.get('name'), studentId: Number(fields.get('studentId')),
        })
        setRegister(false)
      }
      const account = await api<Account>('/authentication/login', 'POST', { email: email.trim() })
      onLogin(account)
    } catch (cause) { setError(errorText(cause)) }
    finally { setBusy(false) }
  }

  return <main className="auth-page">
    <section className="auth-intro">
      <Brand />
      <div className="auth-story">
        <h1>UNC Charlotte Campus participation and rewards.</h1>
        <p>Find campus events, earn points for taking part, and redeem them for rewards.</p>
      </div>
      <div className="auth-rings" aria-hidden="true" />
    </section>
    <section className="auth-form-wrap">
      <div className="auth-form">
        <h2>{register ? 'Create a student account' : 'Welcome back'}</h2>
        <p>{register ? 'Use your university email to register.' : 'Sign in with the email on your campus rewards account.'}</p>
        <div className="auth-tabs" aria-label="Account options">
          {['Sign in', 'Register'].map((label, i) => <button key={label} type="button" aria-pressed={register === Boolean(i)}
            disabled={busy} onClick={() => { setRegister(Boolean(i)); setError('') }}>{label}</button>)}
        </div>
        <form onSubmit={submit}>
          {register && <>
            <label>Student ID<input name="studentId" type="number" min="1" max="2147483647" step="1" required /></label>
            <label>Full name<input name="name" autoComplete="name" required /></label>
          </>}
          <label>{register ? 'University email' : 'Email address'}
            <span className="input-icon"><Mail size={17} /><input type="email" autoComplete="email"
              value={email} onChange={e => setEmail(e.target.value)} placeholder="redacted-93ead82b74@example.com" required /></span>
          </label>
          {error && <p className="form-error" role="alert">{error}</p>}
          <button className="button primary full" disabled={busy}>{busy ? 'Please wait…' : register ? 'Create account' : 'Sign in'}<ArrowRight size={17} /></button>
        </form>
        {!register && <details className="demo-accounts"><summary>Demo accounts <ChevronDown size={15} /></summary>
          {demoAccounts.map(account => (
            <button key={account.email} type="button" disabled={busy} onClick={() => { setEmail(account.email); setError('') }}>
              <span>{account.label}</span>{account.email}
            </button>
          ))}
        </details>}
      </div>
    </section>
  </main>
}
