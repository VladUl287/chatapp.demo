import './assets/main.css'
import { createApp } from 'vue'
import { createPinia } from 'pinia'
import { useWsClient } from 'websockets.otp.js/client'
import App from './App.vue'
import Auth from './Auth.vue'
import router from './router'
import { AuthKey, AuthService } from './services/authService'
import { ClientKey } from './utils'

const WS_BASE_URL = import.meta.env.VITE_WS_URL ?? 'ws://localhost:5288/ws'

async function bootstrap() {
  const auth = new AuthService()

  if (!auth.user.value || !auth.token.value) {
    const authApp = createApp(Auth)
    authApp.provide(AuthKey, auth)
    authApp.mount('#app')
    return
  }

  const app = createApp(App)
  app.provide(AuthKey, auth)
  app.use(createPinia())
  app.use(router)

  try {
    const wsUrl = `${WS_BASE_URL}?access_token=${encodeURIComponent(auth.token.value)}`
    const client = useWsClient({ url: wsUrl })
    await client.connect()
    app.provide(ClientKey, client)
  } catch (err) {
    console.error('WebSocket connection failed:', err)
    auth.logout()
    window.location.reload()
  }

  app.mount('#app')
}

bootstrap()
