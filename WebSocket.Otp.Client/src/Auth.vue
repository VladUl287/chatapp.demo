<template>
    <div class="login-container">
        <form class="login-card" @submit.prevent="handleLogin">
            <h2>Welcome Back</h2>
            <p class="subtitle">Sign in to continue to your chats</p>

            <div v-if="errorMessage" class="error-banner" role="alert">
                {{ errorMessage }}
            </div>

            <div class="form-group">
                <label for="email">Email or Username</label>
                <input id="email" v-model.trim="email" type="text" autocomplete="username"
                    placeholder="user@example.com" required :disabled="isLoading" />
            </div>

            <div class="form-group">
                <label for="password">Password</label>
                <input id="password" v-model="password" type="password" autocomplete="current-password"
                    placeholder="••••••••" required :disabled="isLoading" />
            </div>

            <button type="submit" class="submit-btn" :disabled="isLoading">
                {{ isLoading ? 'Signing in...' : 'Sign In' }}
            </button>
        </form>
    </div>
</template>

<script setup lang="ts">
import { inject, ref } from 'vue'
import { AuthKey } from './services/authService'

const auth = inject(AuthKey)!

const email = ref('guest1')
const password = ref('guest')
const isLoading = ref(false)
const errorMessage = ref('')

const handleLogin = async () => {
    errorMessage.value = ''
    isLoading.value = true

    try {
        await auth.login({ email: email.value, password: password.value })
        window.location.reload()
    } catch (err) {
        errorMessage.value =
            err instanceof Error ? err.message : 'An error occurred during login.'
    } finally {
        isLoading.value = false
    }
}
</script>

<style scoped>
.login-container {
    display: flex;
    justify-content: center;
    align-items: center;
    min-height: 100vh;
    padding: 16px;
    background-color: #0f172a;
    color: #e2e8f0;
    font-family: system-ui, -apple-system, sans-serif;
}

.login-card {
    width: 100%;
    max-width: 380px;
    padding: 2rem;
    background-color: #1e293b;
    border: 1px solid #334155;
    border-radius: 12px;
    box-shadow: 0 10px 25px rgba(0, 0, 0, 0.35);
}

h2 {
    margin: 0 0 0.25rem;
    color: #f8fafc;
    font-size: 1.5rem;
}

.subtitle {
    margin: 0 0 1.5rem;
    color: #94a3b8;
    font-size: 0.9rem;
}

.error-banner {
    margin-bottom: 1rem;
    padding: 0.75rem;
    background-color: rgba(239, 68, 68, 0.15);
    border: 1px solid rgba(248, 113, 113, 0.4);
    border-radius: 8px;
    color: #fca5a5;
    font-size: 0.875rem;
}

.form-group {
    margin-bottom: 1.25rem;
}

label {
    display: block;
    margin-bottom: 0.4rem;
    font-size: 0.85rem;
    font-weight: 500;
    color: #cbd5e1;
}

input {
    width: 100%;
    padding: 0.65rem 0.75rem;
    background-color: #0f172a;
    border: 1px solid #334155;
    border-radius: 8px;
    color: #f8fafc;
    font-family: inherit;
    font-size: 0.95rem;
    box-sizing: border-box;
    transition: border-color 0.15s, box-shadow 0.15s;
}

input::placeholder {
    color: #475569;
}

input:focus {
    outline: none;
    border-color: #6366f1;
    box-shadow: 0 0 0 3px rgba(99, 102, 241, 0.2);
}

input:disabled {
    opacity: 0.6;
    cursor: not-allowed;
}

.submit-btn {
    width: 100%;
    padding: 0.75rem;
    margin-top: 0.25rem;
    background-color: #6366f1;
    color: #ffffff;
    border: none;
    border-radius: 8px;
    font-family: inherit;
    font-size: 0.95rem;
    font-weight: 500;
    cursor: pointer;
    transition: background-color 0.15s;
}

.submit-btn:hover:not(:disabled) {
    background-color: #4f46e5;
}

.submit-btn:disabled {
    opacity: 0.6;
    cursor: not-allowed;
}
</style>
