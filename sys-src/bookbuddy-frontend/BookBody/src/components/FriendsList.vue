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
  <!-- Add Friend Form -->
  <div>
    <form @submit.prevent="handleAddFriend" class="layout-row">
        <input
          id="friend-name"
          type="text"
          v-model="newFriendName"
          placeholder="Benutzernamen eingeben"
        />
      <button class="standard-btn secondary" type="submit" :disabled="adding">
        {{ adding ? 'Sende...' : 'Anfrage senden' }}
      </button>
    </form>
    <p v-if="addMessage" :class="addMessageType">
      {{ addMessage }}
    </p>
  </div>

  <!-- Friends List -->
  <div v-if="loading">Lade Freunde...</div>
  <div v-else-if="friends.length === 0">Keine Freunde vorhanden</div>
  <div v-else class="list-group">
    <div v-for="(friend, index) in friends" :key="friend.name" class="friend-item">
      <DisplayName v-model="friends[index]" />
      <button @click="handleRemoveFriend(friend.name)" class="action-btn danger" title="Löschen">
        <svg
          xmlns="http://www.w3.org/2000/svg"
          width="16"
          height="16"
          viewBox="0 0 24 24"
          fill="none"
          stroke="currentColor"
          stroke-width="2"
          stroke-linecap="round"
          stroke-linejoin="round"
        >
          <path d="M3 6h18" />
          <path d="M19 6v14c0 1-1 2-2 2H7c-1 0-2-1-2-2V6" />
          <path d="M8 6V4c0-1 1-2 2-2h4c1 0 2 1 2 2v2" />
        </svg>
      </button>
    </div>
  </div>
</template>

<style scoped>
.friend-item {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 12px ;
}
</style>
