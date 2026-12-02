import { useEffect, useRef, useState } from 'react'
import type { FormEvent, ReactNode } from 'react'
import { Building2, Clock, GraduationCap, LoaderCircle, X } from 'lucide-react'
import type { LucideIcon } from 'lucide-react'
import { errorText } from './api'
import { dateTimeRange } from './format'
import type { CampusEvent } from './types'

export function Brand() {
  return <div className="brand">
    <span className="brand-mark"><GraduationCap size={27} strokeWidth={1.8} /></span>
    <span><strong>Charlotte</strong><small>Campus Rewards</small></span>
  </div>
}

export function Empty({ icon: Icon, title, children }: { icon: LucideIcon; title: string; children?: ReactNode }) {
  return <div className="empty"><span className="empty-icon"><Icon size={24} /></span>
    <h3>{title}</h3>{children && <div>{children}</div>}</div>
}

export function Loading() {
  return <p className="loading" role="status"><LoaderCircle size={18} className="spin" /> Loading…</p>
}

export function EventSchedule({ event }: { event: CampusEvent }) {
  return <>
    {event.organizationNames.length > 0 && <span><Building2 size={15} />{event.organizationNames.join(', ')}</span>}
    <span><Clock size={15} />{dateTimeRange(event.startTime, event.endTime)}</span>
  </>
}

export function FormDialog({ title, submitLabel, close, submit, children, danger = false }: {
  title: string; submitLabel: string; close: () => void
  submit: (fields: FormData) => Promise<void>; children: ReactNode; danger?: boolean
}) {
  const dialog = useRef<HTMLDialogElement>(null)
  const sending = useRef(false)
  const [pending, setPending] = useState(false)
  const [error, setError] = useState('')
  useEffect(() => {
    const element = dialog.current!
    element.showModal()
    return () => element.close()
  }, [])

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    if (sending.current) return
    const fields = new FormData(event.currentTarget)
    sending.current = true
    setPending(true)
    setError('')
    try {
      await submit(fields)
      close()
    } catch (cause) { setError(errorText(cause)) }
    finally { sending.current = false; setPending(false) }
  }

  return <dialog ref={dialog} aria-labelledby="dialog-title" onCancel={event => {
    event.preventDefault()
    if (!sending.current) close()
  }}>
    <div className="dialog-header"><h2 id="dialog-title">{title}</h2>
      <button className="icon-button" type="button" aria-label="Close dialog" onClick={close} disabled={pending}><X size={20} /></button>
    </div>
    <form onSubmit={handleSubmit}>
      <div className="dialog-body">{children}{error && <div className="form-error" role="alert">{error}</div>}</div>
      <div className="dialog-footer">
        <button type="button" className="button subtle" disabled={pending} onClick={close}>Cancel</button>
        <button type="submit" className={'button ' + (danger ? 'danger' : 'primary')} disabled={pending}>
          {pending && <LoaderCircle size={16} className="spin" />}{submitLabel}
        </button>
      </div>
    </form>
  </dialog>
}

