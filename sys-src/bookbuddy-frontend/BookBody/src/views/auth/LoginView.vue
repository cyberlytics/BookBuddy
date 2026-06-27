<script setup lang="ts">
//Form states
import { ref } from 'vue'
import { fetchAuthLogin } from '@/services/api.ts'
import router from '@/router'

const loginUsername = ref('')
const loginPassword = ref('')
const message = ref('')
const messageType = ref<'success' | 'error'>('success')
const loading = ref(false)

async function handleSubmit() {
  // Validation
  if (!loginUsername.value || !loginPassword.value) {
    message.value = 'Bitte alle Felder ausfüllen'
    messageType.value = 'error'
    return
  }

  loading.value = true
  try {
    await fetchAuthLogin(loginUsername.value, loginUsername.value).then(() => {
      message.value = 'Erfolgreich angemeldet'
      messageType.value = 'success'
      router.push('/')
    })
  } catch (error) {
    message.value = 'Ein Fehler ist aufgetreten' + error
    messageType.value = 'error'
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <form class="auth-form" @submit.prevent="handleSubmit">
    <div class="field">
      <label for="login-username">Benutzername</label>
      <input
        id="login-username"
        type="text"
        autocapitalize="none"
        spellcheck="false"
        v-model="loginUsername"
      />
    </div>

    <div class="field">
      <label for="login-password">Passwort</label>
      <input id="login-password" type="password" v-model="loginPassword" />
    </div>

    <button class="auth-submit" type="submit">
      {{ loading ? 'Anmeldung wird verarbeitet...' : 'Anmelden' }}
    </button>
    <p v-if="message" :class="messageType">
      {{ message }}
    </p>
  </form>
</template>
