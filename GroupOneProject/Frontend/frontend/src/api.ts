import type { Account, CampusEvent, Dashboard, Reward, WorkspaceData } from './types'
import type { Student } from './types/Student'

export class ApiError extends Error {
  status: number
  constructor(status: number, message: string) {
    super(message)
    this.status = status
  }
}

export function errorText(error: unknown) {
  return error instanceof Error ? error.message : 'Something went wrong. Please try again.'
}

export async function api<T = void>(path: string, method = 'GET', body?: unknown, signal?: AbortSignal): Promise<T> {
  let response: Response
  try {
    response = await fetch('/api' + path, {
      method, signal, credentials: 'same-origin', cache: 'no-store',
      headers: body === undefined ? undefined : { 'Content-Type': 'application/json' },
      body: body === undefined ? undefined : JSON.stringify(body),
    })
  } catch {
    throw new Error('The campus server could not be reached. Check the connection and try again.')
  }
  const json = response.headers.get('content-type')?.includes('json')
    ? await response.json() : undefined
  if (!response.ok) {
    const fieldError = json?.errors && Object.values(json.errors).flat()[0]
    const fallback = response.status === 401 ? 'Please sign in again.'
      : response.status === 403 ? 'Your account does not have access to this action.'
      : 'The request could not be completed. Please try again.'
    throw new ApiError(response.status, json?.message || fieldError || fallback)
  }
  return json as T
}

export async function loadWorkspace(account: Account, signal?: AbortSignal): Promise<WorkspaceData> {
  const student = account.role === 'Student'
  const [events, rewards, dashboard, students] = await Promise.all([
    api<CampusEvent[]>('/events', 'GET', undefined, signal),
    api<Reward[]>('/rewards', 'GET', undefined, signal),
    student ? api<Dashboard>('/students/me/dashboard', 'GET', undefined, signal) : null,
    student ? [] : api<Student[]>('/students', 'GET', undefined, signal),
  ])
  return { events, rewards, dashboard, students }
}
