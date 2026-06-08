import { describe, it, expect } from 'vitest'
import { toUtcIso, toDateInputValue } from '../date'

describe('date helpers', () => {
  it('round-trips a date through UTC with no day shift', () => {
    for (const date of ['2026-06-05', '2026-12-31', '2024-02-29']) {
      expect(toUtcIso(date)).toBe(`${date}T00:00:00.000Z`)
      expect(toDateInputValue(toUtcIso(date))).toBe(date)
    }
  })

  it('treats null/empty as no date', () => {
    expect(toUtcIso(null)).toBeNull()
    expect(toUtcIso('')).toBeNull()
    expect(toDateInputValue(null)).toBe('')
    expect(toDateInputValue('')).toBe('')
  })

  it('fails on an unparseable date', () => {
    expect(toUtcIso('not-a-date')).toBeNull()
    expect(toDateInputValue('not-a-date')).toBe('')
  })
})
