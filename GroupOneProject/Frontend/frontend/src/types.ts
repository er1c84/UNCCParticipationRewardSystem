import type { Student } from './types/Student'

export interface Account {
  userId: string
  name: string
  email: string
  role: 'Student' | 'OrgMember'
  organizationId: string | null
  organizationName: string | null
  isOrganizationAdmin: boolean
}

export interface Activity {
  activityId: string
  name: string
  description: string
  pointValue: number
  locationInVenue: string | null
  startTime: string | null
  endTime: string | null
  rules: string[]
}

export interface CampusEvent {
  eventId: string
  eventName: string
  organizationNames: string[]
  startTime: string
  endTime: string
  registrationCount: number
  registered: boolean
  registeredStudentIds: number[] | null
  checkInCount: number | null
  activities: Activity[]
}

export interface OrganizationDirectoryEntry {
  organizationId: string
  name: string
  eventNames: string[]
}

export interface Reward {
  rewardId: string
  name: string
  cost: number
  quantity: number
}

export interface Dashboard {
  points: number
  earnedPoints: number
  completedActivities: number
  attendedEvents: number
  history: {
    id: string
    eventName: string | null
    activityName: string
    occurredAt: string
    awardedPoints: number
  }[]
}

export interface WorkspaceData {
  events: CampusEvent[]
  rewards: Reward[]
  students: Student[]
  dashboard: Dashboard | null
}

export type RunAction = (operation: () => Promise<unknown>, message: string) => Promise<void>

export type Page =
    | 'dashboard'
    | 'calendar'
    | 'events'
    | 'organizations'
    | 'registrations'
    | 'history'
    | 'rewards'
