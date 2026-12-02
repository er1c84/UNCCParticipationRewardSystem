const dateTimeFormat = new Intl.DateTimeFormat(undefined, {
  month: 'short', day: 'numeric', year: 'numeric', hour: 'numeric', minute: '2-digit',
})
export const dateTime = (value: string) => dateTimeFormat.format(new Date(value))
export const dateTimeRange = (start: string, end: string) => dateTimeFormat.formatRange(new Date(start), new Date(end))
export const initials = (name: string) => name.trim().split(/\s+/).filter(Boolean).slice(0, 2).map(word => word[0]).join('').toUpperCase()
export const field = (form: FormData, key: string) => String(form.get(key) ?? '').trim()
