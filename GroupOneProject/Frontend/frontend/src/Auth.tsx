import { useState } from 'react'
import type { FormEvent } from 'react'
import { ArrowRight, ChevronDown, GraduationCap, Mail } from 'lucide-react'
import { api, errorText } from './api'
import { Brand } from './ui'
import type { Account } from './types'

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
        <div className="auth-emblem" aria-hidden="true"><GraduationCap size={51} strokeWidth={1.4} /></div>
        <h1>Campus participation<br /> and rewards.</h1>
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
          {[['Student', 'john@example.com'], ['Organization admin', 'volunteers-admin@example.com'], ['Organization member', 'career-member@example.com']].map(([role, address]) =>
            <button key={address} type="button" disabled={busy} onClick={() => { setEmail(address); setError('') }}><span>{role}</span>{address}</button>)}
        </details>}
      </div>
    </section>
  </main>
}
