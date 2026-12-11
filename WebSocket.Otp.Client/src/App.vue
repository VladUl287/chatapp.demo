<template>
  <div class="layout">
    <aside class="sidebar">
      <div class="tabs" role="tablist">
        <button role="tab" :aria-selected="mode === 'chats'" :class="{ active: mode === 'chats' }" type="button"
          @click="mode = 'chats'">Chats</button>
        <button role="tab" :aria-selected="mode === 'users'" :class="{ active: mode === 'users' }" type="button"
          @click="mode = 'users'">Users</button>
      </div>

      <nav v-if="mode === 'users'">
        <button v-for="item in nav" :key="item.id" type="button" class="nav-item" @click="selectChat(item.id)">
          <span class="icon">👤</span>
          <span>{{ item.name }}</span>
        </button>
      </nav>
      <nav v-else>
        <RouterLink v-for="item in chats" :key="item.id" :to="{ name: 'chat', params: { id: item.id } }"
          class="nav-item" active-class="active">
          <span class="icon">▦</span>
          <span>{{item.users.find(c => c.id !== auth.user.value?.id)?.name}}</span>
        </RouterLink>
      </nav>
      <div class="spacer" />
      <div class="user">
        <span>{{ auth.user.value?.name }}</span>
        <button type="button" class="link" @click="auth.logout()">Logout</button>
      </div>
    </aside>

    <main class="content">
      <RouterView v-slot="{ Component }">
        <component :is="Component" />
      </RouterView>
    </main>
  </div>
</template>

<script setup lang="ts">
import { RouterView, useRouter } from 'vue-router'
import { useAuth } from '@/services/useAuth'
import { inject, onMounted, ref } from 'vue'
import { ClientKey } from './utils.ts'
import type { User } from './services/authService.ts'

const auth = useAuth()

const mode = ref<'users' | 'chats'>('chats')

const client = inject(ClientKey)!

const nav = ref<User[]>([])
const chats = ref<Chat[]>([])
onMounted(async () => {
  chats.value = await client.send<any, Chat[]>('chats/get', {
    count: 25,
    skip: 0,
  })
  nav.value = await client.send<any, User[]>('users/get', {
    hasCommonChat: false,
    count: 25,
    skip: 0
  })
})

type Chat = {
  id: string,
  users: User[]
}

const router = useRouter()
const selectChat = async (userId: string) => {
  const chat = await client.send<any, Chat>('chats/getOrCreate', { userId })
  router.push({ path: 'chat', query: { id: chat.id } })
  chats.value.push(chat)
  mode.value = 'chats'
}
</script>

<style scoped>
.layout {
  display: grid;
  grid-template-columns: 240px 1fr;
  height: 100vh;
  width: 100%;
  background: #0f172a;
  color: #e2e8f0;
  font-family: system-ui, sans-serif;
}

.sidebar {
  display: flex;
  gap: 4px;
  flex-direction: column;
  padding: 16px 12px;
  border-right: 1px solid #334155;
  background: #1e293b;
}

.tabs {
  display: flex;
  gap: 4px;
}

.tabs button {
  width: 100%;
  padding: 10px 12px;
  border-radius: 8px;
  border: none;
  color: #fff;
  cursor: pointer;
  background-color: transparent;
}

.tabs button.active {
  background: #6366f1;
}

nav {
  display: flex;
  flex-direction: column;
  gap: 4px;
  color: #94a3b8;
  text-decoration: none;
}

.nav-item {
  display: flex;
  align-items: center;
  gap: 10px;
  padding: 10px 12px;
  border-radius: 8px;
  color: #94a3b8;
  text-decoration: none;
  background: #334155;
  font-size: 0.9rem;
  transition: background 0.15s, color 0.15s;
}

button.nav-item {
  cursor: pointer;
  border-color: #334155;
  font-family: system-ui, -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Oxygen, Ubuntu, Cantarell, 'Open Sans', 'Helvetica Neue', sans-serif;
}

.nav-item:hover {
  background: #334155;
  color: #e2e8f0;
}

.nav-item.active {
  background: #6366f1;
  color: #fff;
}

.icon {
  width: 16px;
  text-align: center;
}

.spacer {
  flex: 1;
}

.user {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 12px;
  border-top: 1px solid #334155;
  font-size: 0.85rem;
  color: #cbd5e1;
}

.link {
  background: none;
  border: 0;
  color: #818cf8;
  cursor: pointer;
  font-size: 0.85rem;
}

.link:hover {
  text-decoration: underline;
}

.content {
  overflow: auto;
  padding: 24px;
}
</style>