<template>
  <div class="layout">
    <aside class="sidebar">
      <div class="tabs" role="tablist">
        <button v-for="tab in (['chats', 'users'] as const)" :key="tab" role="tab" type="button"
          :aria-selected="mode === tab" :class="{ active: mode === tab }" @click="mode = tab">
          {{ tab === 'chats' ? 'Chats' : 'Users' }}
        </button>
      </div>

      <div v-if="isLoading" class="status-text">Loading...</div>
      <div v-else-if="error" class="status-text error">{{ error }}</div>

      <nav v-else-if="mode === 'users'" class="nav-list">
        <p v-if="users.length === 0" class="status-text">No new users found.</p>
        <button v-for="user in users" :key="user.id" type="button" class="nav-item" :disabled="isCreatingChat"
          @click="startChat(user.id)">
          <img :src="user.avatar || 'https://placehold.co/35x35'" :alt="user.name" class="avatar" />
          <span class="truncate">{{ user.name }}</span>
        </button>
      </nav>

      <nav v-else class="nav-list">
        <p v-if="chats.length === 0" class="status-text">No active chats.</p>
        <RouterLink v-for="chat in chats" :key="chat.id" :to="{ name: 'chat', params: { id: chat.id } }"
          class="nav-item" active-class="active">
          <img :src="getChatPartner(chat)?.avatar || 'https://placehold.co/35x35'"
            :alt="getChatPartner(chat)?.name || 'Chat avatar'" class="avatar" />
          <span class="truncate">{{ getChatPartner(chat)?.name }}</span>
        </RouterLink>
      </nav>

      <div class="spacer" />

      <div class="user-footer">
        <span class="truncate">{{ auth.user.value?.name }}</span>
        <button type="button" class="link" @click="logout">Logout</button>
      </div>
    </aside>

    <main class="content">
      <RouterView />
    </main>
  </div>
</template>

<script setup lang="ts">
import { inject, onMounted, onUnmounted, ref } from 'vue'
import { RouterView, useRouter } from 'vue-router'
import { useAuth } from '@/services/useAuth'
import { ClientKey } from './utils'
import type { User } from './services/authService'

type Chat = {
  id: string
  users: User[]
}

const auth = useAuth()
const router = useRouter()
const client = inject(ClientKey)!

const mode = ref<'users' | 'chats'>('chats')
const users = ref<User[]>([])
const chats = ref<Chat[]>([])
const isLoading = ref(true)
const isCreatingChat = ref(false)
const error = ref<string | null>(null)

const getChatPartner = (chat: Chat): User | undefined => {
  return chat.users.find((u) => u.id !== auth.user.value?.id)
}

const startChat = async (userId: string) => {
  if (isCreatingChat.value) return
  isCreatingChat.value = true

  try {
    const chat = await client.send<{ userId: string }, Chat>('chats/getOrCreate', { userId })

    if (!chats.value.some((c) => c.id === chat.id)) {
      chats.value.unshift(chat)
    }

    users.value = users.value.filter((u) => u.id !== userId)

    mode.value = 'chats'
    await router.push({ name: 'chat', params: { id: chat.id } })
  } catch (err) {
    console.error('Failed to open chat:', err)
  } finally {
    isCreatingChat.value = false
  }
}

const logout = () => {
  auth.logout()
  window.location.reload()
}

onMounted(async () => {
  try {
    const [fetchedChats, fetchedUsers] = await Promise.all([
      client.send<Record<string, number>, Chat[]>('chats/get', { count: 25, skip: 0 }),
      client.send<Record<string, unknown>, User[]>('users/get', {
        hasCommonChat: false,
        count: 25,
        skip: 0,
      }),
    ])

    chats.value = fetchedChats
    users.value = fetchedUsers
  } catch (err) {
    error.value = 'Failed to load sidebar data.'
    console.error(err)
  } finally {
    isLoading.value = false
  }
})

const off = client.receive('chats/created', async (value: Chat) => {
  chats.value.push(value)
})

onUnmounted(off)
</script>

<style scoped>
.layout {
  display: grid;
  grid-template-columns: .3fr 1fr;
  height: 100vh;
  width: 100%;
  background: #0f172a;
  color: #e2e8f0;
  font-family: system-ui, -apple-system, sans-serif;
}

.avatar {
  width: 35px;
  height: 35px;
  border-radius: 6px;
  object-fit: cover;
  flex-shrink: 0;
  background: #334155;
}

.sidebar {
  display: flex;
  flex-direction: column;
  gap: 8px;
  padding: 16px 12px;
  border-right: 1px solid #334155;
  background: #1e293b;
  overflow: hidden;
}

.tabs {
  display: flex;
  gap: 4px;
  background: #0f172a;
  padding: 4px;
  border-radius: 10px;
}

.tabs button {
  flex: 1;
  padding: 8px 12px;
  border-radius: 6px;
  border: none;
  color: #94a3b8;
  font-weight: 500;
  cursor: pointer;
  background: transparent;
  transition: background 0.15s, color 0.15s;
}

.tabs button:hover {
  color: #e2e8f0;
}

.tabs button.active {
  background: #6366f1;
  color: #fff;
}

.nav-list {
  display: flex;
  flex-direction: column;
  gap: 4px;
  overflow-y: auto;
}

.nav-item {
  display: flex;
  align-items: center;
  gap: 10px;
  width: 100%;
  padding: 10px 12px;
  border: none;
  border-radius: 8px;
  background: transparent;
  color: #94a3b8;
  font-family: inherit;
  font-size: 0.9rem;
  text-align: left;
  text-decoration: none;
  cursor: pointer;
  transition: background 0.15s, color 0.15s;
}

.nav-item:hover:not(:disabled) {
  background: #334155;
  color: #e2e8f0;
}

.nav-item.active {
  background: #6366f1;
  color: #fff;
}

.nav-item:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

.icon {
  width: 16px;
  flex-shrink: 0;
  text-align: center;
}

.truncate {
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.status-text {
  padding: 12px;
  font-size: 0.85rem;
  color: #64748b;
  text-align: center;
}

.status-text.error {
  color: #f87171;
}

.spacer {
  flex: 1;
}

.user-footer {
  display: flex;
  justify-content: space-between;
  align-items: center;
  gap: 8px;
  padding: 12px 8px 4px;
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
  flex-shrink: 0;
}

.link:hover {
  text-decoration: underline;
}

.content {
  overflow: auto;
  padding: 24px;
}
</style>
