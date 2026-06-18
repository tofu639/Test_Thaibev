import { describe, expect, it } from 'vitest'
import { parseChoices, toIsoDateFromThaiInput, type Question } from './api'

describe('api helpers', () => {
  it('converts dd/mm/yyyy text to ISO date', () => {
    expect(toIsoDateFromThaiInput('05/07/2001')).toBe('2001-07-05')
  })

  it('rejects invalid calendar dates', () => {
    expect(() => toIsoDateFromThaiInput('31/02/2001')).toThrow('valid date')
  })

  it('parses question choices safely', () => {
    const question: Question = {
      id: 1,
      number: 1,
      text: 'Question',
      correctChoiceKey: 'A',
      choicesJson: '[{"key":"A","text":"Vue"}]',
    }

    expect(parseChoices(question)).toEqual([{ key: 'A', text: 'Vue' }])
  })
})
