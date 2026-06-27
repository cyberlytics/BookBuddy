<script setup lang="ts">
import { ref } from 'vue'
import { fetchAuthRegister } from '@/services/api.ts'
import router from '@/router'

//Form states
const newUsername = ref('')
const newDisplayname = ref('')
const newPassword = ref('')
const confirmPassword = ref('')
const message = ref('')
const messageType = ref<'success' | 'error'>('success')
const loading = ref(false)

async function handleSubmit() {
  // Validation
  if (!newUsername.value || !newDisplayname.value || !newPassword.value || !confirmPassword.value) {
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
    await fetchAuthRegister(newUsername.value, newDisplayname.value, newPassword.value).then(() => {
      message.value = 'Erfolgreich registriert'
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
    <p class="auth-fineprint">
      Bitte beachte, dass sich dein Benutzername nach der Kontoerstellung nicht mehr ändern lässt.
    </p>
    <div class="field">
      <label for="reg-username">Benutzername</label>
      <input
        id="reg-username"
        type="text"
        autocapitalize="none"
        spellcheck="false"
        v-model="newUsername"
      />
    </div>

    <div class="field">
      <label for="reg-displayname">Anzeigename</label>
      <input id="reg-displayname" type="text" v-model="newDisplayname" />
    </div>

    <div class="field">
      <label for="reg-password">Passwort</label>
      <input id="reg-password" type="password" v-model="newPassword" />
    </div>

    <div class="field">
      <label for="reg-confirm">Passwort bestätigen</label>
      <input id="reg-confirm" type="password" v-model="confirmPassword" />
    </div>

    <button class="auth-submit" type="submit">
      {{ loading ? 'Konto wird erstellt...' : 'Konto erstellen' }}
    </button>
    <p v-if="message" :class="messageType">
      {{ message }}
    </p>
  </form>
</template>
