const API_BASE = import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:49912/api'

export type Person = { id: number; fullName: string; birthDate: string; age: number; address: string }
export type ApprovalDocument = { id: number; title: string; status: number; reason?: string }
export type Product = { id: number; code: string }
export type Question = {
  id: number
  number: number
  text: string
  correctChoiceKey: string
  choicesJson: string
}
export type Choice = { key: string; text: string }
export type CommentEntry = { id: number; displayName: string; message: string; createdAtUtc: string }

export async function api<T>(path: string, options: RequestInit = {}): Promise<T> {
  const token = localStorage.getItem('token')
  const headers = new Headers(options.headers)
  headers.set('Content-Type', 'application/json')

  if (token) {
    headers.set('Authorization', `Bearer ${token}`)
  }

  const response = await fetch(`${API_BASE}${path}`, { ...options, headers })
  if (!response.ok) {
    const message = await response.text()
    throw new Error(message || `HTTP ${response.status}`)
  }

  if (response.status === 204) {
    return undefined as T
  }

  return response.json() as Promise<T>
}

export function parseChoices(question: Question): Choice[] {
  try {
    return JSON.parse(question.choicesJson) as Choice[]
  } catch {
    return []
  }
}

export function toIsoDateFromThaiInput(value: string): string {
  const [day, month, year] = value.split('/').map((item) => Number(item))
  if (!day || !month || !year) {
    throw new Error('Birth Day must be dd/mm/yyyy.')
  }

  const date = new Date(year, month - 1, day)
  if (date.getFullYear() !== year || date.getMonth() !== month - 1 || date.getDate() !== day) {
    throw new Error('Birth Day must be a valid date.')
  }

  return `${year.toString().padStart(4, '0')}-${month.toString().padStart(2, '0')}-${day.toString().padStart(2, '0')}`
}
