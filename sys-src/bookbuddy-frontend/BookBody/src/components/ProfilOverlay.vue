<script setup lang="ts">
import { ref, onMounted } from 'vue'
import AppOverlay from './AppOverlay.vue'
import PasswordChange from '@/components/PasswordChange.vue'
import FriendsList from '@/components/FriendsList.vue'
import DisplayName from '@/components/DisplayName.vue'
import { useUserStore } from '@/stores/user.ts'
import { storeToRefs } from 'pinia'
import { fetchAuthLogout, fetchMeDelete } from '@/services/api.ts'
import router from '@/router'

// User state
const userStore = useUserStore()
const { currentUser } = storeToRefs(userStore)
const showPasswordChange = ref(false)

async function logout() {
  try {
    await fetchAuthLogout().then(() =>
      router.push('/'))
  } catch (error) {
    console.error(error)
  }
}
async function deleteKonto() {
  if (!confirm('Wollen sie wirklich ihr Konto löschen?')) {
    return
  }
  try {
    await fetchMeDelete()
  } catch (error) {
    console.error(error)
  }
}
// Load data on mount
onMounted(() => {
  userStore.loadUsers()
})
</script>

<template>
  <AppOverlay>
    <div class="profile-container">
      <h1>Profil</h1>

      <!-- User Profile Section -->
      <section class="profile-section">
        <DisplayName v-if="currentUser" :user="currentUser" />
      </section>

      <!-- Friends List Component -->
      <section class="profile-section">
        <h2>Freunde</h2>
        <FriendsList />
      </section>

      <!-- Password Section -->
      <section class="profile-section">
        <h2>Konto</h2>
        <div class="layout-column">
          <div class="layout-row">
            <button @click="logout()" class="active-btn" title="Abmelden">Abmelden</button>
            <button @click="showPasswordChange = !showPasswordChange" class="standard-btn">
              {{ showPasswordChange ? 'Passwort ändern  ˅' : 'Passwort ändern   ˄' }}
            </button>
          </div>
          <div v-if="showPasswordChange">
            <PasswordChange />
          </div>
          <button @click="deleteKonto()" class="standard-btn danger" title="Löschen">Konto löschen</button>
        </div>
      </section>
    </div>
  </AppOverlay>
</template>

<style scoped>
.profile-container {
  width: fit-content;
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
