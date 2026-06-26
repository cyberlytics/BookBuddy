<script setup lang="ts">
import { ref } from 'vue'
import type { Book, User } from '@/types'
import { fetchBookIdPatch, fetchBookLoanDelete, fetchBookLoanPost } from '@/services/api.ts'
import { useBookStore } from '@/stores/books.ts'
import { useUserStore } from '@/stores/user.ts'

const props = defineProps<{
  book: Book
  currentUser: User
}>()

const bookStore = useBookStore()
const userStore = useUserStore()

// Form state
const friendId = ref<number>(-1)
const addMessage = ref('')
const addMessageType = ref<'success' | 'error'>('success')
const loading = ref(false)

// loan Book
async function loanBook(userId?: number) {
  loading.value = true
  if (!userId || userId < 0) {
    addMessage.value = 'Nutzer ungültig'
    addMessageType.value = 'error'
    loading.value = false
    return
  }
  await fetchBookLoanPost(props.book.id!, userId).then(() => {
    bookStore.reloadBooks()
    addMessage.value = 'Buch verliehen'
    addMessageType.value = 'success'
  })
  loading.value = false
}

// mark Book
async function markFavourite() {
  try {
    await fetchBookIdPatch(props.book.id!, { isMarked: !props.book.isMarked }).then(() =>
      bookStore.reloadBooks(),
    )
  } catch (error) {
    console.error('Error removing book:', error)
  }
}

// return Book
async function returnBook() {
  try {
    await fetchBookLoanDelete(props.book.id!).then(() => {
      bookStore.reloadBooks()
    })
  } catch (error) {
    console.error('Error removing book:', error)
  }
}
</script>

<template>
  <div class="layout-column">
    <div v-if="book.owner?.username == currentUser.username">
      <div v-if="book.loanTo" class="layout-row">
        <div>verliehen an: {{ book.loanTo?.username }}</div>
        <button @click="returnBook()" class="standard-btn secondary" title="Zurückbekommen">
          zurück bekommen
        </button>
      </div>
      <div v-else class="layout-column">
        <form @submit.prevent="loanBook(friendId)" class="layout-row">
          <select id="friend" v-model="friendId">
            <option disabled value="-1">Wähle einen Freund aus</option>
            <option v-for="friend in userStore.friends" :key="friend.id" :value="friend.id">
              {{ friend.displayName }}
            </option>
          </select>
          <button
            class="standard-btn secondary"
            type="submit"
            :disabled="loading"
            title="Verleihen"
          >
            {{ loading ? 'Sende...' : 'verleihen' }}
          </button>
        </form>
        <p v-if="addMessage" :class="addMessageType">
          {{ addMessage }}
        </p>
      </div>
    </div>
    <div v-else-if="book.loanTo?.username == currentUser.username" class="layout-row">
      <div>geliehen von: {{ book.owner?.username }}</div>
      <button @click="returnBook()" class="standard-btn secondary" title="Zurückgeben">
        zurückgeben
      </button>
    </div>
    <div v-else class="layout-row">
      <div>gehört: {{ book.owner?.displayName }}</div>
      <button
        @click="loanBook(currentUser.id)"
        class="standard-btn secondary"
        :disabled="book.loanTo != undefined"
        title="Ausleihen"
      >
        {{ book.loanTo ? 'nicht ausleihbar' : 'ausleihen' }}
      </button>
    </div>

    <button @click="markFavourite()" class="action-btn secondary" title="Merken">
      {{ book.isMarked ? 'nicht mehr merken' : 'merken' }}
    </button>
  </div>
</template>

<style scoped></style>
