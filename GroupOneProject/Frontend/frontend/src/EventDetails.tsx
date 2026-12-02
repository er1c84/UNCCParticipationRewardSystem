import { useState } from 'react'
import { ArrowLeft, CalendarDays, Check, CheckCheck, ChevronRight, Clock, ClipboardCheck, Layers, MapPin, Plus, ShieldCheck, Trash2, Users } from 'lucide-react'
import { api } from './api'
import { dateTimeRange, field } from './format'
import { Empty, EventSchedule, FormDialog } from './ui'
import type { Account, Activity, CampusEvent, RunAction } from './types'
import type { Student } from './types/Student'

type Dialog = { kind: 'createActivity' | 'removeEvent' }
  | { kind: 'attendance' | 'removeActivity'; activity: Activity }

function activitySchedule(activity: Activity, event: CampusEvent) {
  const { startTime, endTime } = activity
  if (!startTime || !endTime) return null
  if (Date.parse(startTime) === Date.parse(event.startTime) && Date.parse(endTime) === Date.parse(event.endTime)) return null
  return dateTimeRange(startTime, endTime)
}

export default function EventDetails({ event, account, students, run, busy }: {
  event: CampusEvent; account: Account; students: Student[]; run: RunAction; busy: boolean
}) {
  const [dialog, setDialog] = useState<Dialog | null>(null)
  const organizer = account.role === 'OrgMember'
  const path = '/events/' + event.eventId
  const roster = students.filter(student => event.registeredStudentIds?.includes(student.studentId))
  const close = () => setDialog(null)
  return <>
    <a className="text-link back" href="#/events"><ArrowLeft size={16} /> All events</a>
    <section className="panel detail-head">
      <span className="big-icon"><CalendarDays size={28} /></span><div className="grow"><h2>{event.eventName}</h2>
        <div className="meta"><EventSchedule event={event} />
          <span><Users size={15} />{event.registrationCount} registered</span>
          <span><Layers size={15} />{event.activities.length} {event.activities.length === 1 ? 'activity' : 'activities'}</span></div></div>
      {!organizer && (event.registered ? <span className="registered"><Check size={15} /> Registered</span>
        : <button className="button primary" disabled={busy} onClick={() => { void run(() => api(path + '/registrations', 'POST'),
          'Registered for ' + event.eventName + '.').catch(() => {}) }}>Register for event<ChevronRight size={16} /></button>)}
      {account.isOrganizationAdmin && <button className="icon-button destructive" aria-label="Remove event"
        title="Remove event" onClick={() => setDialog({ kind: 'removeEvent' })}><Trash2 size={18} /></button>}
    </section>
    <section className="panel"><div className="panel-heading"><h2><Layers size={19} />Event activities</h2>
      {organizer && <button className="button primary small" onClick={() => setDialog({ kind: 'createActivity' })}><Plus size={16} /> Add activity</button>}</div>
      {event.activities.length === 0 ? <Empty icon={Layers} title="No activities yet" /> :
        <div className="activity-list">{event.activities.map(activity => {
          const schedule = activitySchedule(activity, event)
          return <article className="activity-card" key={activity.activityId}>
            <div className="item-heading"><h3>{activity.name}</h3><span className="points">{activity.pointValue} pts</span></div>
            <p>{activity.description}</p>
            {(activity.locationInVenue || schedule) && <div className="meta">
              {activity.locationInVenue && <span><MapPin size={15} />{activity.locationInVenue}</span>}
              {schedule && <span><Clock size={15} />{schedule}</span>}
            </div>}
            {activity.rules.length > 0 && <div className="activity-chips">
              {activity.rules.includes('NoDuplicateActivityRule') && <span className="chip"><ShieldCheck size={13} /> One completion per student</span>}
              {activity.rules.includes('ActivityExpirationRule') && <span className="chip"><Clock size={13} /> Ends at closing time</span>}
            </div>}
            {organizer && <div className="row-actions">
              <button className="button subtle small" onClick={() => setDialog({ kind: 'attendance', activity })}><ClipboardCheck size={15} /> Record attendance</button>
              <button className="icon-button destructive" aria-label={'Remove ' + activity.name} title="Remove activity"
                onClick={() => setDialog({ kind: 'removeActivity', activity })}><Trash2 size={16} /></button>
            </div>}
          </article>
        })}</div>}
    </section>
    {organizer && <section className="panel"><div className="panel-heading"><h2><Users size={19} />Registered students</h2>
      <span className="count-label">{roster.length} registered</span></div>
      {roster.length === 0 ? <Empty icon={Users} title="No students registered yet" />
        : <ul className="roster">{roster.map(s => <li key={s.studentId}><CheckCheck size={17} />{s.name}<small>Student ID {s.studentId}</small></li>)}</ul>}
    </section>}
    {dialog?.kind === 'createActivity' && <FormDialog title="Add activity" submitLabel="Add activity" close={close}
      submit={fields => {
        const start = field(fields, 'start'), end = field(fields, 'end')
        if (Boolean(start) !== Boolean(end) || (start && new Date(end) <= new Date(start)))
          return Promise.reject(new Error('Enter both times, with the end after the start.'))
        return run(() => api(path + '/activities', 'POST', {
          name: field(fields, 'name'), description: field(fields, 'description'),
          pointValue: Number(field(fields, 'points')), location: field(fields, 'location') || null,
          startTime: start ? new Date(start).toISOString() : null, endTime: end ? new Date(end).toISOString() : null,
          preventDuplicates: fields.has('duplicates'), checkExpiration: fields.has('expiration'),
        }), 'Activity added.')
      }}>
      <label>Activity name<input name="name" required autoFocus /></label>
      <label>Description<textarea name="description" rows={2} required /></label>
      <div className="form-grid"><label>Point value<input name="points" type="number" min="1" max="2147483647" defaultValue="10" required /></label>
        <label>Location <small>(optional)</small><input name="location" /></label></div>
      <div className="form-grid"><label>Starts <small>(optional)</small><input name="start" type="datetime-local" /></label>
        <label>Ends <small>(optional)</small><input name="end" type="datetime-local" /></label></div>
      <fieldset><legend>Participation rules</legend>
        <label className="check"><input name="duplicates" type="checkbox" /> Allow one completion per student</label>
        <label className="check"><input name="expiration" type="checkbox" /> Reject check-ins after the end time</label>
      </fieldset>
    </FormDialog>}
    {dialog?.kind === 'attendance' && <FormDialog title="Record attendance" submitLabel="Record attendance" close={close}
      submit={fields => run(() => api(path + '/activities/' + dialog.activity.activityId + '/participation', 'POST',
        { studentId: Number(field(fields, 'student')) }), 'Attendance recorded. The student earned ' + dialog.activity.pointValue + ' points.')}>
      <p className="dialog-note"><strong>{dialog.activity.name}</strong> · {dialog.activity.pointValue} points</p>
      <div><label htmlFor="attendance-student">Student</label><select id="attendance-student" name="student" defaultValue="" required><option value="" disabled>Select a student</option>
        {students.map(s => <option key={s.studentId} value={s.studentId}>{s.name} · {s.studentId}</option>)}
      </select></div>
    </FormDialog>}
    {dialog?.kind === 'removeActivity' && <FormDialog title="Remove activity" submitLabel="Remove activity" close={close} danger
      submit={() => run(() => api(path + '/activities/' + dialog.activity.activityId, 'DELETE'), 'Activity removed.')}>
      <p>Remove <strong>{dialog.activity.name}</strong> from this event? Existing attendance records will be kept.</p>
    </FormDialog>}
    {dialog?.kind === 'removeEvent' && <FormDialog title="Remove event" submitLabel="Remove event" close={close} danger
      submit={async () => { await run(() => api(path, 'DELETE'), 'Event removed.'); window.location.hash = '/events' }}>
      <p>Remove <strong>{event.eventName}</strong>, its activities, and its registrations? Previously awarded points will be kept.</p>
    </FormDialog>}
  </>
}
