
import {
  Activity as ActivityIcon,
  ArrowRight,
  CalendarCheck,
  CalendarDays,
  CheckCheck,
  CircleDollarSign,
  ClipboardCheck,
  Clock,
  Gift,
  Layers,
  Ticket,
  Trophy,
  Users,
} from 'lucide-react'
import type { LucideIcon } from 'lucide-react'
import EventList from './EventList'
import { Empty } from './ui'
import { dateTime } from './format'
import type { Account, Dashboard, RunAction, WorkspaceData } from './types'

export function Overview({
                           data,
                           account,
                           run,
                           busy,
                         }: {
  data: WorkspaceData
  account: Account
  run: RunAction
  busy: boolean
}) {
  const { events, dashboard } = data
  const organization = account.organizationName ?? 'Organization'

  const stats: [string, number, LucideIcon][] = dashboard ? [
    ['Available points', dashboard.points, CircleDollarSign],
    ['Registered events', events.filter(e => e.registered).length, Ticket],
    ['Events attended', dashboard.attendedEvents, CalendarCheck],
    ['Activities completed', dashboard.completedActivities, Trophy],
  ] : [
    [organization + ' events', events.length, CalendarDays],
    ['Activities', events.reduce((n, e) => n + e.activities.length, 0), Layers],
    ['Registrations', events.reduce((n, e) => n + e.registrationCount, 0), Users],
    ['Recorded check-ins', events.reduce((n, e) => n + (e.checkInCount ?? 0), 0), ClipboardCheck],
  ]

  return (
      <>
        <div className="stat-grid">
          {stats.map(([label, value, Icon], index) => (
              <div className={'stat stat-' + index} key={label}>
                <span className="stat-label">{label}</span>
                <strong>{value.toLocaleString()}</strong>
                <span className="stat-icon"><Icon size={22} /></span>
              </div>
          ))}
        </div>

        <section className="hero">
          <div className="hero-copy">
            <h2>{dashboard ? 'Discover campus events' : organization + ' events'}</h2>
            <p>
              {dashboard
                  ? 'Earn points by taking part in campus activities.'
                  : 'Manage activities, view registrations, and record attendance.'}
            </p>
            <a className="button gold small" href="#/events">
              {dashboard ? 'Browse events' : 'Manage events'} <ArrowRight size={16} />
            </a>
          </div>
          <div className="hero-art" aria-hidden="true">
            <span className="orbit one" />
            <span className="orbit two" />
            <span className="orbit three" />
            <span className="hero-medal">
            {dashboard
                ? <Trophy size={48} strokeWidth={1.45} />
                : <CalendarCheck size={48} strokeWidth={1.45} />}
          </span>
          </div>
        </section>
        

        <EventList
            account={account}
            events={events}
            run={run}
            busy={busy}
            mode="dashboard"
        />
      </>
  )
}

export function History({ dashboard }: { dashboard: Dashboard }) {
  return (
      <section className="panel">
        <div className="panel-heading">
          <h2><ActivityIcon size={19} />Participation history</h2>
          <span className="count-label">{dashboard.earnedPoints.toLocaleString()} pts earned</span>
        </div>

        {dashboard.history.length === 0
            ? <Empty icon={Clock} title="No activity recorded yet">
              Completed activities and their points will appear here.
            </Empty>
            : (
                <div className="history-list">
                  {dashboard.history.map(item => (
                      <article key={item.id}>
                        <span className="list-icon"><CheckCheck size={20} /></span>
                        <div>
                          <h3>{item.activityName}</h3>
                          <p>{item.eventName ?? 'Event unavailable'}</p>
                          <small>{dateTime(item.occurredAt)}</small>
                        </div>
                        <span className="points">
                  <Gift size={14} />+{item.awardedPoints} pts
                </span>
                      </article>
                  ))}
                </div>
            )}
      </section>
  )
}
