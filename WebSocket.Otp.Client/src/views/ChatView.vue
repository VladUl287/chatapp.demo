<template>
  <main class="chat">
    <header class="chat-header">
      <h1>Chat {{ chatId ?? '' }}</h1>
      <span v-if="loading" class="status">Loading…</span>
      <span v-else-if="error" class="status error">{{ error }}</span>
    </header>

    <div ref="scroller" class="messages">
      <p v-if="!messages.length && !loading" class="empty">No messages yet. Say hi!</p>

      <div v-for="m in messages" :key="m.id" class="row" :class="{ mine: isMine(m) }">
        <div class="bubble">
          <div class="meta">
            <span class="author">{{ m.user?.name ?? m.userId }}</span>
            <time :datetime="m.createdAt">{{ formatTime(m.createdAt) }}</time>
          </div>
          <p class="content">{{ m.content }}</p>
        </div>
      </div>
    </div>

    <form class="composer" @submit.prevent="sendMessage">
      <textarea v-model="draft" placeholder="Type a message…" rows="1" @keydown.enter.exact.prevent="sendMessage" />
      <button type="submit" :disabled="sending || !draft.trim()">
        {{ sending ? 'Sending…' : 'Send' }}
      </button>
    </form>
  </main>
</template>

<script setup lang="ts">
import { nextTick, onMounted, ref, watch } from 'vue'
import { inject } from 'vue'
import { useRoute } from 'vue-router'
import type { User } from '@/services/authService'
import { ClientKey } from '@/utils'
import { useAuth } from '@/services/useAuth'

type Message = {
  id: string
  content: string
  user: User
  chatId: string
  userId: string
  createdAt: string
}

const route = useRoute()
const client = inject(ClientKey)!
const auth = useAuth()

const chatId = route.query.id as string | undefined

const messages = ref<Message[]>([])
const loading = ref(false)
const error = ref<string | null>(null)
const sending = ref(false)
const draft = ref('')
const scroller = ref<HTMLElement | null>(null)

function isMine(m: Message) {
  return m.userId === auth.user.value?.id
}

function formatTime(iso: string) {
  return new Date(iso).toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' })
}

async function load() {
  if (!chatId) return
  loading.value = true
  error.value = null
  try {
    const res = await client.send<any, Message[]>('messages/get', {
      chatId,
      skip: 0,
      count: 25,
    })
    messages.value = res ?? []
    await scrollToBottom()
  } catch (e: any) {
    error.value = e?.message ?? 'Failed to load messages'
  } finally {
    loading.value = false
  }
}

async function sendMessage() {
  const text = draft.value.trim()
  if (!text || sending.value || !chatId) return
  sending.value = true
  try {
    const created = await client.send<any, Message>('messages/send', {
      chatId,
      content: text,
    })
    messages.value.push(created)
    draft.value = ''
    await scrollToBottom()
  } catch (e: any) {
    error.value = e?.message ?? 'Failed to send message'
  } finally {
    sending.value = false
  }
}

async function scrollToBottom() {
  await nextTick()
  if (scroller.value) {
    scroller.value.scrollTop = scroller.value.scrollHeight
  }
}

// Re-load when navigating to a different chat without remounting the view
watch(
  () => route.query.id,
  () => load(),
)

onMounted(load)
</script>

<style scoped>
.chat {
  display: flex;
  flex-direction: column;
  height: 100%;
  min-height: 0;
  gap: 12px;
}

.chat-header {
  display: flex;
  align-items: baseline;
  gap: 12px;
}

.chat-header h1 {
  font-size: 1.25rem;
  margin: 0;
}

.status {
  font-size: 0.85rem;
  color: #94a3b8;
}

.status.error {
  color: #f87171;
}

.messages {
  flex: 1;
  min-height: 0;
  overflow-y: auto;
  display: flex;
  flex-direction: column;
  gap: 10px;
  padding: 4px;
}

.empty {
  color: #64748b;
  text-align: center;
  margin-top: 24px;
}

.row {
  display: flex;
  justify-content: flex-start;
}

.row.mine {
  justify-content: flex-end;
}

.bubble {
  max-width: 70%;
  background: #1e293b;
  border: 1px solid #334155;
  border-radius: 12px;
  padding: 8px 12px;
}

.row.mine .bubble {
  background: #4338ca;
  border-color: #4f46e5;
}

.meta {
  display: flex;
  gap: 8px;
  font-size: 0.7rem;
  color: #94a3b8;
  margin-bottom: 4px;
}

.row.mine .meta {
  color: #c7d2fe;
  justify-content: flex-end;
}

.author {
  font-weight: 600;
}

.content {
  margin: 0;
  white-space: pre-wrap;
  word-break: break-word;
}

.composer {
  display: flex;
  gap: 8px;
  align-items: flex-end;
}

textarea {
  flex: 1;
  resize: none;
  padding: 10px 12px;
  border-radius: 10px;
  border: 1px solid #334155;
  background: #0f172a;
  color: #e2e8f0;
  font: inherit;
  outline: none;
}

textarea:focus {
  border-color: #6366f1;
}

button {
  padding: 10px 16px;
  border: 0;
  border-radius: 10px;
  background: #6366f1;
  color: #fff;
  font-weight: 600;
  cursor: pointer;
}

button:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}
</style>