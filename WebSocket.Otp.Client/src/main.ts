import './assets/main.css'
import { createApp, type InjectionKey } from 'vue'
import { createPinia } from 'pinia'
import App from './App.vue'
import router from './router'
import { useWsClient } from 'websockets.otp.js/client'
import { AuthKey, AuthService } from './services/authService.ts'
import { ClientKey } from './utils.ts'

const app = createApp(App)

const auth = new AuthService()
const token = await auth.login({ email: 'guest1', password: 'guest' })

app.provide(AuthKey, auth)

const client = useWsClient({ url: 'ws://localhost:5288/ws?access_token=' + token })
await client.connect()

app.provide(ClientKey, client)

app.use(createPinia())
app.use(router)

app.mount('#app')
