import { inject } from 'vue'
import { AuthKey } from './authService'

export function useAuth() {
  const auth = inject(AuthKey)
  if (!auth) throw new Error('AuthService not provided')
  return auth
}