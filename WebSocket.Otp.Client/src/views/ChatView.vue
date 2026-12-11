<template>
  <main class="chat">
    <header class="chat-header">
      <h1>Chat</h1>
      <span v-if="loading" class="status">Loading…</span>
      <span v-else-if="error" class="status error" role="alert">{{ error }}</span>
    </header>

    <div ref="scroller" class="messages">
      <p v-if="!messages.length && !loading" class="empty">
        No messages yet. Say hi!
      </p>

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

    <div class="typing-indicator" aria-live="polite">
      <template v-if="typingLabel">
        <span class="typing-dots" aria-hidden="true">
          <i /><i /><i />
        </span>
        <span>{{ typingLabel }}</span>
      </template>
    </div>

    <form class="composer" @submit.prevent="sendMessage">
      <textarea ref="textareaRef" v-model="draft" name="draft" placeholder="Type a message…" rows="1"
        :disabled="sending" @input="handleInput" @keydown.enter.exact.prevent="sendMessage" />
      <button type="submit" :disabled="sending || !draft.trim()">
        {{ sending ? 'Sending…' : 'Send' }}
      </button>
    </form>
  </main>
</template>

<script setup lang="ts">
import { computed, inject, nextTick, onBeforeUnmount, onUnmounted, ref, watch } from 'vue'
import { useRoute } from 'vue-router'
import type { User } from '@/services/authService'
import { useAuth } from '@/services/useAuth'
import { ClientKey } from '@/utils'

type Message = {
  id: string
  content: string
  user?: User
  chatId: string
  userId: string
  createdAt: string
}

const route = useRoute()
const client = inject(ClientKey)!
const auth = useAuth()

const chatId = computed(() => (route.params.id as string) ?? '')

const messages = ref<Message[]>([])
const loading = ref(false)
const error = ref<string | null>(null)
const sending = ref(false)
const draft = ref('')

const scroller = ref<HTMLElement | null>(null)
const textareaRef = ref<HTMLTextAreaElement | null>(null)

let activeRequestId = 0

const isMine = (m: Message) => m.userId === auth.user.value?.id

const formatTime = (iso: string) =>
  new Date(iso).toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' })

const scrollToBottom = async () => {
  await nextTick()
  if (scroller.value) {
    scroller.value.scrollTop = scroller.value.scrollHeight
  }
}

const autoResize = () => {
  const el = textareaRef.value
  if (!el) return
  el.style.height = 'auto'
  el.style.height = `${Math.min(el.scrollHeight, 150)}px`
}

const loadMessages = async (id: string) => {
  if (!id) {
    messages.value = []
    return
  }

  const requestId = ++activeRequestId
  loading.value = true
  error.value = null
  messages.value = []

  try {
    const res = await client.send<Record<string, unknown>, Message[]>('messages/get', {
      chatId: id,
      skip: 0,
      count: 25,
    })

    if (requestId !== activeRequestId) return

    messages.value = res ?? []
    await scrollToBottom()
  } catch (err) {
    if (requestId !== activeRequestId) return
    error.value = err instanceof Error ? err.message : 'Failed to load messages'
  } finally {
    if (requestId === activeRequestId) {
      loading.value = false
    }
  }
}

const sendMessage = async () => {
  const text = draft.value.trim()
  if (!text || sending.value || !chatId.value) return

  sending.value = true
  error.value = null

  try {
    const created = await client.send<Record<string, unknown>, Message>('messages/create', {
      chatId: chatId.value,
      content: text,
    })

    if (!messages.value.some((m) => m.id === created.id)) {
      messages.value.push(created)
    }

    draft.value = ''
    if (textareaRef.value) {
      textareaRef.value.style.height = 'auto'
    }
    await scrollToBottom()
  } catch (err) {
    error.value = err instanceof Error ? err.message : 'Failed to send message'
  } finally {
    sending.value = false
  }
}

watch(chatId, (newId) => loadMessages(newId), { immediate: true })

const chatTypingEventOff = client.receive('chat/typing', async (payload: { chatId: string, user: User }) => {
  if (chatId.value !== payload.chatId) {
    return
  }

  const existing = typingUsers.value.get(payload.user.id)
  if (existing) clearTimeout(existing.timer)

  const timer = setTimeout(() => {
    typingUsers.value.delete(payload.user.id)
  }, TYPING_TIMEOUT_MS)

  typingUsers.value.set(payload.user.id, {
    name: payload.user.name,
    timer,
  })
})

const typingUsers = ref<Map<string, { name: string; timer: ReturnType<typeof setTimeout> }>>(
  new Map(),
)

let lastTypingSentAt = 0
const TYPING_THROTTLE_MS = 2000
const TYPING_TIMEOUT_MS = 3500

const typingLabel = computed(() => {
  const names = Array.from(typingUsers.value.values()).map((u) => u.name)
  if (names.length === 0) return ''
  if (names.length === 1) return `${names[0]} is typing…`
  if (names.length === 2) return `${names[0]} and ${names[1]} are typing…`
  return `${names[0]} and ${names.length - 1} others are typing…`
})

const handleInput = () => {
  autoResize()
  notifyTyping()
}

const notifyTyping = () => {
  if (!chatId.value || !draft.value.trim()) return

  const now = Date.now()
  if (now - lastTypingSentAt < TYPING_THROTTLE_MS) return

  lastTypingSentAt = now

  client.send('chat/typing', chatId.value)
}

const clearAllTyping = () => {
  typingUsers.value.forEach((entry) => clearTimeout(entry.timer))
  typingUsers.value.clear()
  lastTypingSentAt = 0
}

const messageCreatedEventOff = client.receive('message/created', async (value: Message) => {
  if (chatId.value !== value.chatId) {
    return
  }
  messages.value.push(value)
  await scrollToBottom()
})

watch(chatId, () => clearAllTyping())
onBeforeUnmount(() => {
  clearAllTyping()
  messageCreatedEventOff()
  chatTypingEventOff()
})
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
  padding-bottom: 12px;
  border-bottom: 1px solid #334155;
}

.chat-header h1 {
  font-size: 1.25rem;
  margin: 0;
  color: #f8fafc;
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
  padding: 4px 8px 4px 4px;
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
  line-height: 1.4;
}

.composer {
  display: flex;
  gap: 8px;
  align-items: flex-end;
  padding-top: 4px;
}

textarea {
  flex: 1;
  resize: none;
  max-height: 150px;
  overflow-y: auto;
  padding: 10px 12px;
  border-radius: 10px;
  border: 1px solid #334155;
  background: #1e293b;
  color: #e2e8f0;
  font: inherit;
  line-height: 1.4;
  outline: none;
  transition: border-color 0.15s;
}

textarea:focus {
  border-color: #6366f1;
}

textarea:disabled {
  opacity: 0.6;
}

button {
  padding: 10px 16px;
  border: 0;
  border-radius: 10px;
  background: #6366f1;
  color: #fff;
  font-weight: 600;
  cursor: pointer;
  transition: background-color 0.15s;
}

button:hover:not(:disabled) {
  background: #4f46e5;
}

button:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

.typing-indicator {
  display: flex;
  align-items: center;
  gap: 8px;
  min-height: 20px;
  padding: 0 4px;
  font-size: 0.8rem;
  color: #94a3b8;
}

.typing-dots {
  display: inline-flex;
  align-items: center;
  gap: 3px;
}

.typing-dots i {
  width: 5px;
  height: 5px;
  border-radius: 50%;
  background-color: #818cf8;
  animation: typingBounce 1.2s infinite ease-in-out;
}

.typing-dots i:nth-child(2) {
  animation-delay: 0.15s;
}

.typing-dots i:nth-child(3) {
  animation-delay: 0.3s;
}

@keyframes typingBounce {

  0%,
  60%,
  100% {
    transform: translateY(0);
    opacity: 0.4;
  }

  30% {
    transform: translateY(-3px);
    opacity: 1;
  }
}
</style>
