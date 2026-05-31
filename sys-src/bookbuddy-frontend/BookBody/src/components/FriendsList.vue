<script setup lang="ts">
import { ref, onMounted } from 'vue'
import {
  getFriends,
  addFriend,
  removeFriend,
  type User
} from '@/services/mockApi'
import DisplayName from '@/components/DisplayName.vue'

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
  try {
    friends.value = await getFriends()
  } catch (error) {
    console.error('Error loading friends:', error)
  } finally {
    loading.value = false
  }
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
  try {
    const result = await addFriend(newFriendName.value.trim())
    addMessage.value = result.message
    addMessageType.value = result.success ? 'success' : 'error'

    if (result.success) {
      newFriendName.value = ''
      if (result.friend) {
        friends.value.push(result.friend)
      }
    }
  } catch (error) {
    addMessage.value = 'Ein Fehler ist aufgetreten'+error
    addMessageType.value = 'error'
  } finally {
    adding.value = false
  }
}

  // Handle remove friend
  async function handleRemoveFriend(friendName: string) {
    if (!confirm('Möchten Sie diesen Freund wirklich entfernen?')) {
      return
    }

    try {
      const result = await removeFriend(friendName)
      if (result.success) {
        friends.value = friends.value.filter(f => f.name !== friendName)
      }
      alert(result.message)
    } catch (error) {
      console.error('Error removing friend:', error)
    }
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
        <div v-for="(friend) in friends" :key="friend.name" class="friend-item">
          <DisplayName
            :name="friend.name"
            :displayname="friend.displayname"
            @update:displayname="(newName) => loadFriends()"
          />
          <button @click="handleRemoveFriend(friend.name)">Löschen</button>
        </div>
      </div>
  </section>
</template>

<style scoped>
/* No CSS as requested - only HTML and JS */
</style>
