<script setup lang="ts">
import {
  type Book,
  loanBookApi,
  markeBookApi,
  returnBookApi,
  type User,
} from '@/services/mockApi.ts'
import { ref } from 'vue'

const props = defineProps<{
  book: Book
  currentUser: User
}>()
// Add friend state
const friendName = ref('')
const addMessage = ref('')
const addMessageType = ref<'success' | 'error'>('success')
const loading = ref(false)

async function handleLoanBook() {
  addMessage.value = ''

  if (!friendName.value.trim()) {
    addMessage.value = 'Bitte Benutzernamen eingeben'
    addMessageType.value = 'error'
    return
  }
  await loanBook(friendName.value)
}
async function loanBook(username: string) {
  loading.value = true
  await loanBookApi(props.book.id!, username)
    .then((result) => {
      addMessage.value = result.message
      addMessageType.value = result.success ? 'success' : 'error'
      if (result.success) {
        friendName.value = ''
      }
    })
    .then(() => {
      //TODO: Bücher neu laden
    })
  loading.value = false
}
async function markFavourite() {
  try {
    const result = await markeBookApi(props.book.id!)
    if (result.success) {
      //TODO: Bücher neu Laden
    }
  } catch (error) {
    console.error('Error removing book:', error)
  }
}
async function returnBook() {
  try {
    const result = await returnBookApi(props.book.id!)
    if (result.success) {
      //TODO: Bücher neu Laden
    }
  } catch (error) {
    console.error('Error removing book:', error)
  }
}
</script>

<template>
  <div class="layout-column">
    <div v-if="book.owner?.name == currentUser.name">
      <div v-if="book.borrower" class="layout-row">
        <div>verliehen an: {{ book.borrower?.name }}</div>
        <button @click="returnBook()" class="standard-btn secondary">zurück bekommen</button>
      </div>
      <div v-else class="layout-column">
        <form @submit.prevent="handleLoanBook" class="layout-row">
          <input
            id="friend-name"
            type="text"
            v-model="friendName"
            placeholder="Benutzernamen eingeben"
          />
          <button class="standard-btn secondary" type="submit" :disabled="loading">
            {{ loading ? 'Sende...' : 'verleihen' }}
          </button>
        </form>
        <p v-if="addMessage" :class="addMessageType">
          {{ addMessage }}
        </p>
      </div>
    </div>
    <div v-else-if="book.borrower?.name == currentUser.name" class="layout-row">
      <div>geliehen von: {{ book.owner?.name }}</div>
      <button @click="returnBook()" class="standard-btn secondary">zurückgeben</button>
    </div>
    <div v-else class="layout-row">
      <div>gehört: {{ book.owner?.name }}</div>
      <button
        @click="loanBook(currentUser.name)"
        class="standard-btn secondary"
        :disabled="book.borrower != undefined"
      >
        {{ book.borrower ? 'nicht ausleihbar' : 'ausleihen' }}
      </button>
    </div>

    <div v-if="book.favorite">gemerkt</div>
    <button v-else @click="markFavourite()" class="action-btn secondary">merken</button>
  </div>
</template>

<style scoped></style>
