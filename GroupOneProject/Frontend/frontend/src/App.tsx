import { useCallback, useEffect, useRef, useState, useSyncExternalStore } from 'react'
import { Activity, ArrowLeft, Building2, CalendarDays, CircleAlert, CircleCheck, Gift, LayoutDashboard, LogOut, Menu, Ticket, X } from 'lucide-react'
import type { LucideIcon } from 'lucide-react'
import { api, ApiError, errorText, loadWorkspace } from './api'
import Auth from './Auth'
import EventDetails from './EventDetails'
import EventList from './EventList'
import Organizations from './Organizations'
import { History, Overview } from './Overview'
import Rewards from './Rewards'
import { Brand, Empty, Loading } from './ui'
import { initials } from './format'
import Calendar from './Calendar'
import type { Account, Page, RunAction, WorkspaceData } from './types'
import CircusTent from './assets/CircusTent'
import './App.css'

function subscribeHash(listener: () => void) {
  window.addEventListener('hashchange', listener)
  return () => window.removeEventListener('hashchange', listener)
}
const currentHash = () => window.location.hash.slice(1) || '/dashboard'

function Workspace({ account, endSession }: { account: Account; endSession: () => void }) {
  const [data, setData] = useState<WorkspaceData | null>(null)
  const [loadError, setLoadError] = useState('')
  const [notice, setNotice] = useState<{ text: string; error?: boolean } | null>(null)
  const [busy, setBusy] = useState(false)
  const [menuOpen, setMenuOpen] = useState(false)
  const sequence = useRef(0)
  const actionPending = useRef(false)
  const hash = useSyncExternalStore(subscribeHash, currentHash)
  const [, pageName, eventId] = hash.split('/')
  const student = account.role === 'Student'
  const organization = account.organizationName ?? 'Organization'
  const role = student ? 'Student' : organization + (account.isOrganizationAdmin ? ' · Admin' : ' · Member')

  const nav: [Page, string, LucideIcon][] = [
    ['dashboard', 'Dashboard', LayoutDashboard],
    ['calendar', 'Calendar', CalendarDays],
    ['events', student ? 'Browse events' : organization + ' events', CircusTent],
    ['organizations', 'Organizations', Building2],
    ...(student ? [['registrations', 'My registrations', Ticket], ['history', 'Activity history', Activity]] as [Page, string, LucideIcon][] : []),
    ['rewards', 'Rewards', Gift],
  ]
  
  
  const page = nav.find(([id]) => id === pageName)?.[0] ?? 'dashboard'
  const heading = page === 'dashboard' ? (student ? 'Student dashboard' : organization + ' dashboard')
    : page === 'events' && eventId ? 'Event details' : nav.find(([id]) => id === page)![1]

  const refresh = useCallback((signal?: AbortSignal) => {
    const request = ++sequence.current
    return loadWorkspace(account, signal).then(fresh => {
      if (signal?.aborted || request !== sequence.current) return
      setData(fresh)
      setLoadError('')
    }).catch(cause => {
      if (signal?.aborted || request !== sequence.current) return
      if (cause instanceof ApiError && cause.status === 401) endSession()
      else setLoadError(errorText(cause))
    })
  }, [account, endSession])

  useEffect(() => {
    const controller = new AbortController()
    const update = () => { void refresh(controller.signal) }
    update()
    window.addEventListener('focus', update)
    return () => { controller.abort(); window.removeEventListener('focus', update) }
  }, [refresh, hash])

  const run: RunAction = async (operation, text) => {
    if (actionPending.current) throw new Error('Please wait for the current action.')
    actionPending.current = true
    setBusy(true)
    setNotice(null)
    try {
      await operation()
      setNotice({ text })
      await refresh()
    } catch (cause) {
      if (cause instanceof ApiError && cause.status === 401) endSession()
      else { setNotice({ text: errorText(cause), error: true }); await refresh() }
      throw cause
    } finally { actionPending.current = false; setBusy(false) }
  }

  async function logout() {
    try { await api('/authentication/logout', 'POST'); endSession() }
    catch (cause) { setNotice({ text: errorText(cause), error: true }) }
  }

  const event = data?.events.find(item => item.eventId === eventId)
  return <div className="app-shell">
    <aside className="sidebar">
      <div className="brand-bar"><Brand /><button className="icon-button menu-toggle" aria-expanded={menuOpen} aria-controls="campus-nav"
        aria-label={menuOpen ? 'Close navigation' : 'Open navigation'} onClick={() => setMenuOpen(!menuOpen)}>{menuOpen ? <X /> : <Menu />}</button></div>
      <nav id="campus-nav" aria-label="Main navigation" className={menuOpen ? 'open' : ''}>
        {nav.map(([id, label, Icon]) => <a key={id} aria-current={page === id ? 'page' : undefined}
          href={'#/' + id} onClick={() => { setMenuOpen(false); setNotice(null) }}><Icon size={19} />{label}</a>)}
      </nav>
      <div className="account-block"><span className="avatar">{initials(account.name)}</span>
        <div className="account-text"><strong>{account.name}</strong><small title={role}>{role}</small></div>
        <button type="button" className="icon-button" aria-label="Sign out" title="Sign out" disabled={busy} onClick={logout}><LogOut size={18} /></button></div>
    </aside>
    <div className="workspace">
      <header className="top-bar"><div><h1>{heading}</h1>
        <p>{page === 'dashboard' ? 'Welcome back, ' + account.name.split(' ')[0] + '.' : account.name}</p></div>
        <span className="header-date"><CalendarDays size={15} />{new Date().toLocaleDateString(undefined, { weekday: 'short', month: 'short', day: 'numeric' })}</span>
      </header>
      <main className="page-content" id="main-content">
        {notice && <div className={'notice ' + (notice.error ? 'error' : '')} role={notice.error ? 'alert' : 'status'}>
          {notice.error ? <CircleAlert size={18} /> : <CircleCheck size={18} />}<span>{notice.text}</span>
          <button className="icon-button" aria-label="Dismiss message" onClick={() => setNotice(null)}><X size={15} /></button></div>}
        {page === 'organizations' ? <Organizations endSession={endSession} />
          : loadError ? <div className="panel"><Empty icon={CircleAlert} title="Unable to load the dashboard"><p>{loadError}</p>
            <button className="button subtle" onClick={() => void refresh()}>Try again</button></Empty></div>
          : !data ? <Loading /> : <>
            {page === 'dashboard' && <Overview data={data} account={account} run={run} busy={busy} />}
              {page === 'calendar' && <Calendar events={data.events} />}
              {page === 'events' && !eventId && <EventList events={data.events} account={account} run={run} busy={busy} />}
            {page === 'events' && eventId && (event
              ? <EventDetails key={eventId} event={event} account={account} students={data.students} run={run} busy={busy} />
              : <div className="panel"><Empty icon={CalendarDays} title="This event is unavailable">
                <a href="#/events" className="text-link"><ArrowLeft size={15} /> Back to events</a></Empty></div>)}
            {page === 'registrations' && <EventList mode="registered" events={data.events} account={account} run={run} busy={busy} />}
            {page === 'history' && data.dashboard && <History dashboard={data.dashboard} />}
            {page === 'rewards' && <Rewards rewards={data.rewards} points={data.dashboard?.points ?? 0} account={account} run={run} busy={busy} />}
          </>}
      </main>
    </div>
  </div>
}

export default function App() {
  const [account, setAccount] = useState<Account | null | undefined>(undefined)
  const [startupError, setStartupError] = useState('')
  const [attempt, setAttempt] = useState(0)
  useEffect(() => {
    let active = true
    api<Account>('/authentication/me').then(user => { if (active) { setStartupError(''); setAccount(user) } })
      .catch(cause => {
        if (!active) return
        if (cause instanceof ApiError && cause.status === 401) { setAccount(null); setStartupError('') }
        else setStartupError(errorText(cause))
      })
    return () => { active = false }
  }, [attempt])
  const endSession = useCallback(() => { setAccount(null); window.location.hash = '/dashboard' }, [])
  if (startupError) return <main className="bootstrap"><Brand /><p role="alert">{startupError}</p>
    <button className="button primary" onClick={() => setAttempt(n => n + 1)}>Try again</button></main>
  if (account === undefined) return <main className="bootstrap"><Brand /><Loading /></main>
  if (!account) return <Auth onLogin={user => { window.location.hash = '/dashboard'; setAccount(user) }} />
  return <Workspace key={account.role + account.userId} account={account} endSession={endSession} />
}


