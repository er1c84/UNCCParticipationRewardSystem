import { useRef, useState } from 'react'
import type { FormEvent } from 'react'
import { ArrowRight, ChevronDown, LockKeyhole, Mail } from 'lucide-react'
import { api, errorText } from './api'
import { field } from './format'
import { Brand } from './ui'
import type { Account } from './types'

const demoAdmins = [
  { name: 'UNCC Volunteers', email: 'volunteers-admin@example.com', id: 'VOLUNTEERS' },
  { name: 'Career Development', email: 'career.admin@example.com', id: 'CAREER_DEVELOPMENT' },
  { name: 'Chess Club', email: 'checkmate@example.com', id: 'CHESS_CLUB' },
  { name: 'Code Eight', email: 'programming@example.com', id: 'CODE_EIGHT' },
] as const

declare const __CAMPUS_DEMO_ADMIN_PASSWORDS__: Partial<Record<string, string>>

export default function Auth({ onLogin }: { onLogin: (account: Account) => void }) {
  const [register, setRegister] = useState(false)
  const [accountType, setAccountType] = useState<Account['role']>('Student')
  const [email, setEmail] = useState('')
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')
  const organizationRegistration = register && accountType === 'OrgMember'
  const studentRegistration = register && accountType === 'Student'
  const passwordInput = useRef<HTMLInputElement>(null)

  function selectDemoAccount(email: string, password = '') {
    setEmail(email)
    if (passwordInput.current) passwordInput.current.value = password
    setError('')
  }

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    if (busy) return
    const fields = new FormData(event.currentTarget)
    const password = String(fields.get('password') ?? '')
    setBusy(true)
    setError('')
    try {
      if (organizationRegistration) {
        await api('/organizations/register', 'POST', {
          organizationName: field(fields, 'organizationName'), fullName: field(fields, 'name'), email: email.trim(),
          password,
        })
      } else if (studentRegistration) {
        await api('/students/register', 'POST', {
          email: email.trim(), name: fields.get('name'), studentId: Number(fields.get('studentId')),
        })
      }
      if (register) setRegister(false)
      const account = await api<Account>('/authentication/login', 'POST', {
        email: email.trim(), password: password || undefined,
      })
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
        <h2>{organizationRegistration ? 'Create an organization account' : studentRegistration ? 'Create a student account' : 'Welcome back'}</h2>
        <p>{organizationRegistration ? 'Register a new organization and create its first admin account.'
          : studentRegistration ? 'Use your university email to register.'
            : 'Sign in with your campus rewards email. Organization admins also need their password.'}</p>
        <div className="auth-tabs" aria-label="Account options">
          {['Sign in', 'Register'].map((label, i) => <button key={label} type="button" aria-pressed={register === Boolean(i)}
            disabled={busy} onClick={() => { setRegister(Boolean(i)); setError('') }}>{label}</button>)}
        </div>
        <form onSubmit={submit}>
          {register && <>
            <label>Account type
              <select value={accountType} disabled={busy} onChange={event => {
                setAccountType(event.currentTarget.value === 'OrgMember' ? 'OrgMember' : 'Student')
                setError('')
              }}>
                <option value="Student">Student</option>
                <option value="OrgMember">Organization member</option>
              </select>
            </label>
            {studentRegistration
              ? <label key="student-id">Student ID<input name="studentId" type="number" min="1" max="2147483647" step="1" required /></label>
              : <label key="organization-name">Organization name<input name="organizationName" autoComplete="organization" required /></label>}
            <label>Full name<input name="name" autoComplete="name" required /></label>
          </>}
          <label>{studentRegistration ? 'University email' : 'Email address'}
            <span className="input-icon"><Mail size={17} /><input name="email" type="email" autoComplete="email"
              value={email} onChange={e => setEmail(e.target.value)}
              placeholder={organizationRegistration ? 'you@example.com' : 'redacted-93ead82b74@example.com'} required /></span>
          </label>
          {!studentRegistration && <label key={organizationRegistration ? 'new-password' : 'current-password'}>Password
            <span className="input-icon"><LockKeyhole size={17} aria-hidden="true" />
              <input ref={passwordInput} name="password" type="password"
                autoComplete={organizationRegistration ? 'new-password' : 'current-password'}
                required={organizationRegistration} minLength={organizationRegistration ? 8 : undefined} maxLength={128} />
            </span>
          </label>}
          {error && <p className="form-error" role="alert">{error}</p>}
          <button className="button primary full" disabled={busy}>{busy ? 'Please wait…' : register ? 'Create account' : 'Sign in'}<ArrowRight size={17} /></button>
        </form>
        {!register && <details className="demo-accounts"><summary>Demo accounts <ChevronDown size={15} /></summary>
          <fieldset>
            <legend>Students</legend>
            <button type="button" disabled={busy} onClick={() => selectDemoAccount('jane@example.com')}>
              <span>Jane Doe</span>jane@example.com
            </button>
          </fieldset>
          <fieldset>
            <legend>Organization Admins</legend>
            {demoAdmins.map(admin => <button key={admin.email} type="button" disabled={busy}
              onClick={() => selectDemoAccount(admin.email, __CAMPUS_DEMO_ADMIN_PASSWORDS__['CAMPUS_DEMO_ADMIN_PASSWORD_' + admin.id])}>
              <span>{admin.name}</span>{admin.email}
            </button>)}
          </fieldset>
        </details>}
      </div>
    </section>
  </main>
}
