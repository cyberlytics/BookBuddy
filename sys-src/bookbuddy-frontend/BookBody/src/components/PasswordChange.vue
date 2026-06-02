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
        <label for="old-password">Altes Passwort:</label>
        <input
          id="old-password"
          type="password"
          v-model="oldPassword"
          placeholder="Aktuelles Passwort eingeben"
        />
      </div>
      <div>
        <label for="new-password">Neues Passwort:</label>
        <input
          id="new-password"
          type="password"
          v-model="newPassword"
          placeholder="Neues Passwort eingeben"
        />
      </div>
      <div>
        <label for="confirm-password">Passwort bestätigen:</label>
        <input
          id="confirm-password"
          type="password"
          v-model="confirmPassword"
          placeholder="Neues Passwort wiederholen"
        />
      </div>
      <button type="submit" :disabled="loading">
        {{ loading ? 'Ändere...' : 'Passwort ändern' }}
      </button>
      <p v-if="message" :class="messageType">
        {{ message }}
      </p>
    </form>
  </section>
</template>

<style scoped> </style>
