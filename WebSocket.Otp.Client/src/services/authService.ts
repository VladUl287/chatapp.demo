import { ref } from 'vue'
import type { InjectionKey } from 'vue'

export interface User {
  id: string
  name: string
  avatar?: string
}

export interface Credentials {
  email: string
  password: string
}

export interface RegisterPayload extends Credentials {}

const API_BASE = import.meta.env.VITE_API_URL ?? 'http://localhost:5288'

export class AuthService {
  user = ref<User | null>(null)
  token = ref<string | null>(null)
  loading = ref(false)
  error = ref<string | null>(null)

  constructor() {
    const user = localStorage.getItem('user')
    if(user) {
      this.user.value = JSON.parse(user)
    }
    this.token.value = localStorage.getItem('token')
  }

  async login(creds: Credentials): Promise<User> {
    this.loading.value = true
    this.error.value = null
    try {
      const res = await fetch(`${API_BASE}/auth/login`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(creds),
      })
      const data = await res.json().catch(() => ({}))
      if (!res.ok) {
        throw new Error(data?.message ?? `Login failed (${res.status})`)
      }
      this.user.value = data.user
      this.token.value = data.token
      localStorage.setItem('user', JSON.stringify(data.user))
      localStorage.setItem('token', data.token)
      return data.token
    } catch (e: any) {
      this.error.value = e?.message ?? 'Login failed'
      throw e
    } finally {
      this.loading.value = false
    }
  }

  async register(payload: RegisterPayload): Promise<User> {
    this.loading.value = true
    this.error.value = null
    try {
      const res = await fetch(`${API_BASE}/auth/register`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(payload),
      })
      const data = await res.json().catch(() => ({}))
      if (!res.ok) {
        throw new Error(data?.message ?? `Registration failed (${res.status})`)
      }
      this.user.value = data.user
      this.token.value = data.token
      return data.user
    } catch (e: any) {
      this.error.value = e?.message ?? 'Registration failed'
      throw e
    } finally {
      this.loading.value = false
    }
  }

  logout() {
    localStorage.removeItem('user')
    localStorage.removeItem('token')
  }
}

export const AuthKey: InjectionKey<AuthService> = Symbol('AuthService')