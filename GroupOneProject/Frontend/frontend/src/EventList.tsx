import { useState } from 'react'
import { ArrowRight, CalendarDays, Check, ChevronRight, Layers, MapPin, Plus, Ticket, Users } from 'lucide-react'
import { api } from './api'
import { field, initials } from './format'
import { Empty, EventSchedule, FormDialog } from './ui'
import type { Account, CampusEvent, RunAction } from './types'

export default function EventList({ events, account, run, busy, mode = 'all' }: {
  events: CampusEvent[]; account: Account; run: RunAction; busy: boolean; mode?: 'all' | 'dashboard' | 'registered'
}) {
  const [creating, setCreating] = useState(false)
  const organizer = account.role === 'OrgMember'
  const registered = mode === 'registered'
  const visible = registered ? events.filter(e => e.registered) : mode === 'dashboard' ? events.slice(0, 3) : events
  const title = registered ? 'My registrations' : organizer ? (account.organizationName ?? 'Organization') + ' events' : 'Campus events'

  return <section className="panel">
    <div className="panel-heading"><h2><CalendarDays size={19} />{title}</h2>
      {mode === 'dashboard'
        ? <a className="text-link" href="#/events">View all <ArrowRight size={15} /></a>
        : account.isOrganizationAdmin && <button className="button primary small" onClick={() => setCreating(true)}><Plus size={16} /> Create event</button>}
    </div>
    {visible.length === 0
      ? <Empty icon={registered ? Ticket : CalendarDays} title={registered ? 'No registrations yet' : 'No events to display'}>
          {registered && <a className="text-link" href="#/events">Browse campus events <ArrowRight size={14} /></a>}
        </Empty>
      : <div className="event-list">{visible.map((event, index) => {
        const href = '#/events/' + event.eventId
        const first = event.activities[0]
        return <article className="event-card" key={event.eventId}>
          <div className={'event-initials tone-' + index % 3} aria-hidden="true">{initials(event.eventName)}</div>
          <div className="event-content">
            <h3><a href={href}>{event.eventName}</a></h3>
            <div className="meta"><EventSchedule event={event} />
              <span><Layers size={15} />{event.activities.length} {event.activities.length === 1 ? 'activity' : 'activities'}</span>
              <span><Users size={15} />{event.registrationCount} registered</span>
              {first?.locationInVenue && <span><MapPin size={15} />{first.locationInVenue}</span>}
            </div>
            <div className="activity-chips">{event.activities.slice(0, 2).map(a =>
              <span className="chip" key={a.activityId}>{a.name}<span className="chip-dot">·</span>{a.pointValue} pts</span>)}
              {event.activities.length > 2 && <span className="more-count">+{event.activities.length - 2} more</span>}
            </div>
          </div>
          <div className="event-actions">
            {!organizer && (event.registered
              ? <span className="registered"><Check size={14} /> Registered</span>
              : <button type="button" className="button primary small" disabled={busy}
                  aria-label={'Register for ' + event.eventName}
                  onClick={() => { void run(() => api('/events/' + event.eventId + '/registrations', 'POST'),
                    'Registered for ' + event.eventName + '.').catch(() => {}) }}>Register <ArrowRight size={14} /></button>)}
            <a className="text-link details-link" href={href}>{organizer ? 'Manage event' : 'View details'}<ChevronRight size={15} /></a>
          </div>
        </article>
      })}</div>}

    {creating && <FormDialog
        title="Create event"
        submitLabel="Create event"
        close={() => setCreating(false)}
        submit={fields => {
          const startTime = new Date(`${field(fields, 'startDate')}T${field(fields, 'startTime')}:00`)
          const endTime = new Date(`${field(fields, 'endDate')}T${field(fields, 'endTime')}:00`)

          if (startTime >= endTime) {
            throw new Error('End time must be after start time.');
          }

          return run(
              () => api('/events', 'POST', {
                name: field(fields, 'name'),
                startTime: startTime.toISOString(),
                endTime: endTime.toISOString()
              }),
              'Event created.'
          ).then(() => setCreating(false));
        }}
    >
      <label>
        Event name
        <input name="name" required autoFocus />
      </label>

      <label>
        Start date
        <input name="startDate" type="date" required />
      </label>
      
      <label>
        End date
        <input name="endDate" type="date" required />
      </label>

      <label>
        Start time
        <input name="startTime" type="time" required />
      </label>
      
      <label>
        End time
        <input name="endTime" type="time" required />
      </label>
    </FormDialog>}

  </section>
}
