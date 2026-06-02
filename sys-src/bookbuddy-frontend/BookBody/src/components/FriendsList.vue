<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { type User } from '@/services/mockApi'
import DisplayName from '@/components/DisplayName.vue'
import { addFriend, deleteFriend, getFriends } from '@/data/friends.ts'

// Friends state
const friends = ref<User[]>([])
const loading = ref(true)

// Add friend state
const newFriendName = ref('')
const addMessage = ref('')
const addMessageType = ref<'success' | 'error'>('success')
const adding = ref(false)

// Load friends list
async function loadFriends() {
  loading.value = true
  await getFriends().then((result) => {
    friends.value = result
      loading.value = false
    })
}

// Handle add friend
async function handleAddFriend() {
  addMessage.value = ''

  if (!newFriendName.value.trim()) {
    addMessage.value = 'Bitte Benutzernamen eingeben'
    addMessageType.value = 'error'
    return
  }

  adding.value = true
  await addFriend(newFriendName.value.trim())
    .then((result) => {
      addMessage.value = result.message
      addMessageType.value = result.success ? 'success' : 'error'
      if (result.success) {
        newFriendName.value = ''
      }
    })
    .then(() => {
      loadFriends()
    })
  adding.value = false
}

// Handle remove friend
async function handleRemoveFriend(friendName: string) {
  await deleteFriend(friendName).then(() => {
    loadFriends()
  })
}

// Load data on mount
onMounted(() => {
  loadFriends()
})
</script>

<template>
  <section class="friends-list-section">
    <h2>Freundesliste</h2>

    <!-- Add Friend Form -->
    <div class="add-friend-form">
      <h3>Freund hinzufügen</h3>
      <form @submit.prevent="handleAddFriend">
        <div>
          <label for="friend-name">Benutzername:</label>
          <input
            id="friend-name"
            type="text"
            v-model="newFriendName"
            placeholder="Benutzernamen eingeben"
          />
        </div>
        <button type="submit" :disabled="adding">
          {{ adding ? 'Füge hinzu...' : 'Hinzufügen' }}
        </button>
      </form>
      <p v-if="addMessage" :class="addMessageType">
        {{ addMessage }}
      </p>
    </div>

    <!-- Friends List -->
    <div v-if="loading">Lade Freunde...</div>
    <div v-else-if="friends.length === 0">Keine Freunde vorhanden</div>
    <div v-else class="friends-list">
      <div v-for="(friend, index) in friends" :key="friend.name" class="friend-item">
        <DisplayName v-model="friends[index]" />
        <button @click="handleRemoveFriend(friend.name)">Löschen</button>
      </div>
    </div>
  </section>
</template>

<style scoped>
/* No CSS as requested - only HTML and JS */
</style>
