<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { getCurrentUser, type User } from '@/services/mockApi'
import PasswordChange from '@/components/PasswordChange.vue'
import FriendsList from '@/components/FriendsList.vue'
import DisplayName from '@/components/DisplayName.vue'

// User state
const user = ref<User | null>(null)
const loading = ref(true)
const showPasswordChange = ref(false)

// Load user data
async function loadUser() {
  loading.value = true
  try {
    user.value = await getCurrentUser()
  } catch (error) {
    console.error('Error loading user:', error)
  } finally {
    loading.value = false
  }
}

// Load data on mount
onMounted(() => {
  loadUser()
})
</script>

<template>
  <div class="profile-container">
    <h1>Mein Profil</h1>

    <!-- User Profile Section -->
    <h2>Benutzerkonto</h2>
    <div v-if="loading">Lade Profildaten...</div>
    <div v-else>
      <div>
        <strong>Anzeigename:</strong>
        <DisplayName
          v-if="user"
          :name="user.name"
          v-model:displayname="user.displayname"
        />
      </div>

      <h2>Passwort</h2>
      <button @click="showPasswordChange = !showPasswordChange">
        {{ showPasswordChange ? 'Passwort ändern v' : 'Passwort ändern Ʌ' }}
      </button>
      <div v-if="showPasswordChange">
        <PasswordChange />
      </div>
    </div>

    <!-- Friends List Component -->
    <FriendsList />
  </div>
</template>

<style scoped>
/* No CSS as requested - only HTML and JS */
</style>
