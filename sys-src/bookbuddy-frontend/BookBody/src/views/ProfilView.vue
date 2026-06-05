<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { getCurrentUserApi, type User } from '@/services/mockApi'
import PasswordChange from '@/components/PasswordChange.vue'
import FriendsList from '@/components/FriendsList.vue'
import DisplayName from '@/components/DisplayName.vue'
import { deleteKonto, logout } from '@/data/user.ts'

// User state
const user = ref<User | null>(null)
const loading = ref(true)
const showPasswordChange = ref(false)

// Load user data
async function loadUser() {
  loading.value = true
  try {
    user.value = await getCurrentUserApi()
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
    <h1>Profil</h1>

    <!-- User Profile Section -->
    <section class="profile-section">
      <div v-if="loading">Lade Profildaten...</div>
      <div v-else>
        <DisplayName v-if="user" v-model="user" />
      </div>
    </section>

    <!-- Friends List Component -->
    <section class="profile-section">
      <h2>Freunde</h2>
      <FriendsList />
    </section>

    <!-- Password Section -->
    <section class="profile-section">
      <h2>Konto</h2>
      <div v-if="loading">Lade Profildaten...</div>
      <div v-else class="layout-column">
        <div class="layout-row">
          <button @click="logout" class="standard-btn active">Abmelden</button>
          <button @click="showPasswordChange = !showPasswordChange" class="standard-btn">
            {{ showPasswordChange ? 'Passwort ändern  ˅' : 'Passwort ändern   ˄' }}
          </button>
        </div>
        <div v-if="showPasswordChange">
          <PasswordChange />
        </div>
          <button @click="deleteKonto" class="standard-btn danger">Konto löschen</button>
      </div>
    </section>
  </div>
</template>

<style scoped>
.profile-container {
  max-width: 800px;
  margin: 0 auto;
}

.profile-section {
  padding: 24px 0;
  border-bottom: 1.2px solid var(--color);

  display: flex;
  flex-direction: column;
}

.profile-section:last-child {
  border-bottom: none;
}
</style>
