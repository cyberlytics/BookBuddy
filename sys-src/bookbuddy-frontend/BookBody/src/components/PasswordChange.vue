<script setup lang="ts">
import { ref } from 'vue'
import { updatePasswordApi } from '@/services/mockApi'

// Form state
const oldPassword = ref('')
const newPassword = ref('')
const confirmPassword = ref('')
const message = ref('')
const messageType = ref<'success' | 'error'>('success')
const loading = ref(false)

// Handle password change
async function handleSubmit() {
  message.value = ''

  // Validation
  if (!oldPassword.value || !newPassword.value || !confirmPassword.value) {
    message.value = 'Bitte alle Felder ausfüllen'
    messageType.value = 'error'
    return
  }

  if (newPassword.value !== confirmPassword.value) {
    message.value = 'Neue Passwörter stimmen nicht überein'
    messageType.value = 'error'
    return
  }

  loading.value = true
  try {
    const result = await updatePasswordApi(oldPassword.value, newPassword.value)
    message.value = result.message
    messageType.value = result.success ? 'success' : 'error'

    if (result.success) {
      oldPassword.value = ''
      newPassword.value = ''
      confirmPassword.value = ''
    }
  } catch (error) {
    message.value = 'Ein Fehler ist aufgetreten' + error
    messageType.value = 'error'
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <section class="password-change">
    <form @submit.prevent="handleSubmit">
      <div>
        <input
          id="old-password"
          type="password"
          v-model="oldPassword"
          placeholder="Aktuelles Passwort eingeben"
        />
      </div>
      <div>
        <input
          id="new-password"
          type="password"
          v-model="newPassword"
          placeholder="Neues Passwort eingeben"
        />
      </div>
      <div>
        <input
          id="confirm-password"
          type="password"
          v-model="confirmPassword"
          placeholder="Neues Passwort wiederholen"
        />
      </div>
      <button class="standard-btn secondary"  type="submit" :disabled="loading">
        {{ loading ? 'Ändere...' : 'Speichern' }}
      </button>
      <p v-if="message" :class="messageType">
        {{ message }}
      </p>
    </form>
  </section>
</template>

<style scoped>
.password-change {
  margin-top: 24px;
  margin-bottom: 24px;
}

.password-change form {
  display: flex;
  flex-direction: column;
  gap: 20px;
  max-width: 400px;
}

.password-change div {
  display: flex;
  flex-direction: column;
  gap: 6px;
}
</style>
