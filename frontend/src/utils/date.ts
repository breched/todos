/**
 * Convert an <input type="date"> value ("YYYY-MM-DD") to a UTC ISO-8601 string
 */
export function toUtcIso(date: string | null): string | null {
  if (date === null || date.trim() === '') return null

  const parsed = new Date(`${date.trim()}T00:00:00.000Z`)
  if (Number.isNaN(parsed.getTime())) return null

  return parsed.toISOString()
}

/**
 * Convert a UTC ISO-8601 string from the API back to the value an
 * <input type="date"> expects: "YYYY-MM-DD"
 */
export function toDateInputValue(utcIso: string | null): string {
  if (utcIso === null || utcIso.trim() === '') return ''

  const date = new Date(utcIso)
  if (Number.isNaN(date.getTime())) return ''

  const year = date.getUTCFullYear()
  const month = pad2(date.getUTCMonth() + 1)
  const day = pad2(date.getUTCDate())

  return `${year}-${month}-${day}`
}

function pad2(n: number): string {
  return n.toString().padStart(2, '0')
}
