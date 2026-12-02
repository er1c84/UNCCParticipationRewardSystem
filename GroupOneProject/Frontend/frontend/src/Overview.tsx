
import { useState } from 'react'
import {
  Activity as ActivityIcon,
  ArrowRight,
  CalendarCheck,
  CalendarDays,
  CheckCheck,
  ChevronLeft,
  ChevronRight,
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
import type { Account, CampusEvent, Dashboard, RunAction, WorkspaceData } from './types'

function dateKey(date: Date) {
  const year = date.getFullYear()
  const month = String(date.getMonth() + 1).padStart(2, '0')
  const day = String(date.getDate()).padStart(2, '0')
  return `${year}-${month}-${day}`
}

function CalendarPanel({ events }: { events: CampusEvent[] }) {
  const [currentMonth, setCurrentMonth] = useState(() => {
    const today = new Date()
    return new Date(today.getFullYear(), today.getMonth(), 1)
  })

  const todayKey = dateKey(new Date())
  const year = currentMonth.getFullYear()
  const month = currentMonth.getMonth()

  const firstDay = new Date(year, month, 1)
  const gridStart = new Date(year, month, 1 - firstDay.getDay())

  const days = Array.from({ length: 42 }, (_, index) => {
    const date = new Date(gridStart)
    date.setDate(gridStart.getDate() + index)
    return date
  })

  const monthLabel = currentMonth.toLocaleDateString('en-US', {
    month: 'long',
    year: 'numeric',
  })

  function changeMonth(amount: number) {
    setCurrentMonth(new Date(year, month + amount, 1))
  }

  function eventsOnDate(date: Date) {
    const key = dateKey(date)

    return events.filter(event => {
      if (!event.startTime || !event.endTime) return false

      const start = event.startTime.slice(0, 10)
      const end = event.endTime.slice(0, 10)

      return key >= start && key <= end
    })
  }

  return (
      <section className="calendar-panel">
        <div className="calendar-heading">
          <div className="calendar-title">
          <span className="calendar-heading-icon">
            <CalendarDays size={21} />
          </span>
            <div>
              <h2>Event Calendar</h2>
              <p>See what's happening on campus</p>
            </div>
          </div>

          <div className="calendar-navigation">
            <button
                type="button"
                aria-label="Previous month"
                onClick={() => changeMonth(-1)}
            >
              <ChevronLeft size={19} />
            </button>
            <strong>{monthLabel}</strong>
            <button
                type="button"
                aria-label="Next month"
                onClick={() => changeMonth(1)}
            >
              <ChevronRight size={19} />
            </button>
          </div>
        </div>

        <div className="calendar-grid">
          {['Sun', 'Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat'].map(day => (
              <div className="calendar-weekday" key={day}>
                {day}
              </div>
          ))}

          {days.map(date => {
            const key = dateKey(date)
            const dayEvents = eventsOnDate(date)

            return (
                <div
                    className={[
                      'calendar-day',
                      date.getMonth() !== month ? 'outside-month' : '',
                      key === todayKey ? 'today' : '',
                    ].filter(Boolean).join(' ')}
                    key={key}
                >
                  <span className="calendar-day-number">{date.getDate()}</span>

                  <div className="calendar-day-events">
                    {dayEvents.slice(0, 3).map((event, index) => (
                        <a
                            key={event.eventId}
                            className={`calendar-event event-color-${index % 4}`}
                            href={`#/events/${event.eventId}`}
                            title={event.eventName}
                        >
                          {event.eventName}
                        </a>
                    ))}

                    {dayEvents.length > 3 && (
                        <span className="calendar-more">
                    +{dayEvents.length - 3} more
                  </span>
                    )}
                  </div>
                </div>
            )
          })}
        </div>

        <div className="calendar-footer">
          <span><i className="calendar-legend-dot" /> Scheduled events</span>
          <button
              type="button"
              onClick={() => {
                const today = new Date()
                setCurrentMonth(new Date(today.getFullYear(), today.getMonth(), 1))
              }}
          >
            Today
          </button>
        </div>
      </section>
  )
}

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

  const stats: [string, number, LucideIcon][] = dashboard ? [
    ['Available points', dashboard.points, CircleDollarSign],
    ['Registered events', events.filter(e => e.registered).length, Ticket],
    ['Events attended', dashboard.attendedEvents, CalendarCheck],
    ['Activities completed', dashboard.completedActivities, Trophy],
  ] : [
    ['Organization events', events.length, CalendarDays],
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
            <h2>{dashboard ? 'Discover campus events' : 'Your organization’s events'}</h2>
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
