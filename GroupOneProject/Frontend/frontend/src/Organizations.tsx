import { useEffect, useState } from 'react'
import { Building2, CircleAlert } from 'lucide-react'
import { api, ApiError, errorText } from './api'
import { Empty, Loading } from './ui'
import type { OrganizationDirectoryEntry } from './types'

export default function Organizations({ endSession }: { endSession: () => void }) {
  const [organizations, setOrganizations] = useState<OrganizationDirectoryEntry[] | null>(null)
  const [loadError, setLoadError] = useState('')
  const [attempt, setAttempt] = useState(0)

  useEffect(() => {
    let controller: AbortController | undefined

    async function refresh() {
      controller?.abort()
      controller = new AbortController()
      const { signal } = controller

      try {
        const entries = await api<OrganizationDirectoryEntry[]>('/organizations', 'GET', undefined, signal)
        if (signal.aborted) return
        setOrganizations(entries)
        setLoadError('')
      } catch (cause) {
        if (signal.aborted) return
        if (cause instanceof ApiError && cause.status === 401) endSession()
        else setLoadError(errorText(cause))
      }
    }

    void refresh()
    window.addEventListener('focus', refresh)
    return () => {
      controller?.abort()
      window.removeEventListener('focus', refresh)
    }
  }, [attempt, endSession])

  return <section className="panel">
    <div className="panel-heading"><h2><Building2 size={19} />Organization directory</h2></div>
    {loadError ? <Empty icon={CircleAlert} title="Unable to load organizations">
      <p role="alert">{loadError}</p>
      <button type="button" className="button subtle" onClick={() => setAttempt(value => value + 1)}>Try again</button>
    </Empty> : !organizations ? <Loading />
      : organizations.length === 0 ? <Empty icon={Building2} title="No organizations yet" />
        : <div className="activity-list">{organizations.map(organization => {
          const headingId = 'organization-' + organization.organizationId
          return <article className="activity-card" key={organization.organizationId} aria-labelledby={headingId}>
            <h3 id={headingId}>{organization.name}</h3>
            {organization.eventNames.length > 0
              ? <ul className="roster" aria-label="Upcoming and ongoing events">
                {organization.eventNames.map((name, index) => <li key={name + index}>{name}</li>)}
              </ul>
              : <p>No upcoming or ongoing events.</p>}
          </article>
        })}</div>}
  </section>
}
