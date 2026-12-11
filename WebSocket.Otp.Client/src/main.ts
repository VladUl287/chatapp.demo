import './assets/main.css'
import { createApp, type InjectionKey } from 'vue'
import { createPinia } from 'pinia'
import App from './App.vue'
import router from './router'
import { useWsClient } from 'websockets.otp.js/client'
import { AuthKey, AuthService } from './services/authService.ts'
import { ClientKey } from './utils.ts'
import Auth from './Auth.vue'

const auth = new AuthService()

if(!auth.user.value) {
    const authApp = createApp(Auth)

    authApp.provide(AuthKey, auth)

    authApp.mount('#app')
}
else {
    const app = createApp(App)

    app.provide(AuthKey, auth)

    const client = useWsClient({ url: 'ws://localhost:5288/ws?access_token=' + auth.token.value })
    await client.connect()

    app.provide(ClientKey, client)

    app.use(createPinia())
    app.use(router)

    app.mount('#app')
}
