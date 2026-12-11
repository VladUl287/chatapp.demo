<template>
    <div class="login-container">
        <form class="login-card" @submit.prevent="handleLogin">
            <h2>Welcome Back</h2>
            <p class="subtitle">Sign in to continue to your chats</p>

            <div v-if="errorMessage" class="error-banner">
                {{ errorMessage }}
            </div>

            <div class="form-group">
                <label for="email">Email</label>
                <input id="email" v-model="email" type="name" placeholder="user@example.com" required
                    :disabled="isLoading" />
            </div>

            <div class="form-group">
                <label for="password">Password</label>
                <input id="password" v-model="password" type="password" placeholder="••••••••" required
                    :disabled="isLoading" />
            </div>

            <button type="submit" class="submit-btn" :disabled="isLoading">
                {{ isLoading ? 'Signing in...' : 'Sign In' }}
            </button>
        </form>
    </div>
</template>

<script setup lang="ts">
import { inject, ref } from 'vue'
import { useRouter } from 'vue-router'
import { AuthKey } from './services/authService'

const email = ref('guest1')
const password = ref('guest')
const isLoading = ref(false)
const errorMessage = ref('')

const auth = inject(AuthKey)!

const handleLogin = async () => {
    errorMessage.value = ''
    isLoading.value = true

    try {
        await auth.login({ email: email.value, password: password.value })
        window.location.reload()
    } catch (err) {
        errorMessage.value = (err as any).message || 'An error occurred during login.'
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
    background-color: #f4f4f9;
    font-family: system-ui, -apple-system, sans-serif;
}

.login-card {
    background: #ffffff;
    padding: 2rem;
    border-radius: 12px;
    box-shadow: 0 4px 12px rgba(0, 0, 0, 0.08);
    width: 100%;
    max-width: 380px;
}

h2 {
    margin: 0 0 0.25rem;
    color: #1a1a1a;
    font-size: 1.5rem;
}

.subtitle {
    margin: 0 0 1.5rem;
    color: #666;
    font-size: 0.9rem;
}

.error-banner {
    background-color: #fee2e2;
    color: #b91c1c;
    padding: 0.75rem;
    border-radius: 6px;
    font-size: 0.875rem;
    margin-bottom: 1rem;
}

.form-group {
    margin-bottom: 1.25rem;
}

label {
    display: block;
    margin-bottom: 0.4rem;
    font-size: 0.875rem;
    font-weight: 500;
    color: #333;
}

input {
    width: 100%;
    padding: 0.65rem 0.75rem;
    border: 1px solid #d1d5db;
    border-radius: 6px;
    font-size: 0.95rem;
    box-sizing: border-box;
    transition: border-color 0.2s;
}

input:focus {
    outline: none;
    border-color: #4f46e5;
}

.submit-btn {
    width: 100%;
    padding: 0.75rem;
    background-color: #4f46e5;
    color: white;
    border: none;
    border-radius: 6px;
    font-size: 1rem;
    font-weight: 500;
    cursor: pointer;
    transition: background-color 0.2s;
}

.submit-btn:hover:not(:disabled) {
    background-color: #4338ca;
}

.submit-btn:disabled {
    opacity: 0.7;
    cursor: not-allowed;
}
</style>
