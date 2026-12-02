
import { useState } from 'react'
import {
    CalendarDays,
    ChevronLeft,
    ChevronRight,
} from 'lucide-react'
import { dateTimeRange } from './format'
import type { CampusEvent } from './types'

function dateKey(date: Date) {
    const year = date.getFullYear()
    const month = String(date.getMonth() + 1).padStart(2, '0')
    const day = String(date.getDate()).padStart(2, '0')
    return `${year}-${month}-${day}`
}

export default function Calendar({ events }: { events: CampusEvent[] }) {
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
            const start = dateKey(new Date(event.startTime))
            const end = dateKey(new Date(event.endTime))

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
              <span className="calendar-day-number">
                {date.getDate()}
              </span>

                            <div className="calendar-day-events">
                                {dayEvents.slice(0, 3).map((event, index) => {
                                    const label = [event.eventName, event.organizationNames.join(', '),
                                        dateTimeRange(event.startTime, event.endTime)].filter(Boolean).join(' · ')
                                    return <a
                                        key={event.eventId}
                                        className={`calendar-event event-color-${index % 4}`}
                                        href={`#/events/${event.eventId}`}
                                        title={label}
                                        aria-label={label}
                                    >
                                        {event.eventName}
                                    </a>
                                })}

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
        <span>
          <i className="calendar-legend-dot" />
          Scheduled events
        </span>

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
