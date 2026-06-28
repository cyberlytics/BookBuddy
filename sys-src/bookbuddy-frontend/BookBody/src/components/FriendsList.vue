<script setup lang="ts">
import { ref } from 'vue'
import DisplayName from '@/components/DisplayName.vue'
import { useUserStore } from '@/stores/user.ts'
import { useBookStore } from '@/stores/books.ts'
import { storeToRefs } from 'pinia'
import { fetchFriendsAdd, fetchFriendsIdDelete } from '@/services/api.ts'

// Friends state
const userStore = useUserStore()
const bookStore = useBookStore()
const { friends } = storeToRefs(userStore)

// Add friend state
const newFriendName = ref('')
const addMessage = ref('')
const addMessageType = ref<'success' | 'error'>('success')
const adding = ref(false)

// Handle add friend
async function handleAddFriend() {
  addMessage.value = ''

  if (!newFriendName.value.trim()) {
    addMessage.value = 'Bitte Benutzernamen eingeben'
    addMessageType.value = 'error'
    return
  }

  adding.value = true
  await fetchFriendsAdd(newFriendName.value.trim())
    .then(() => {
      addMessage.value = newFriendName.value + ' hinzugefügt als Freundschaft'
      addMessageType.value = 'success'
      newFriendName.value = ''
    })
    .then(() => {
      userStore.reloadUsers()
      bookStore.reloadBooks()
    })
  adding.value = false
}

// Handle remove friend
async function handleRemoveFriend(friendId: number) {
  if (!confirm('Möchten Sie wirklich einen Freund entfernen?')) {
    return
  }
  try {
    await fetchFriendsIdDelete(friendId).then(() => {
      userStore.reloadUsers()
      bookStore.reloadBooks()
    })
  } catch (error) {
    console.error('Error removing book:', error)
  }
}
</script>

<template>
  <div class="layout-column">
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
    <div v-if="friends.length === 0">Keine Freunde vorhanden</div>
    <div v-else class="list-group">
      <div v-for="friend in friends" :key="friend.id" class="friend-item">
        <DisplayName :user="friend" />
        <button @click="handleRemoveFriend(friend.id)" class="action-btn danger" title="Löschen">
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
  </div>
</template>

<style scoped>
.friend-item {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 12px;
}
</style>
