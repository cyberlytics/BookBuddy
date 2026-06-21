<script setup lang="ts">
import {
  type Book,
  createBookApi,
  deleteBookApi,
  updateBookApi,
  type User,
} from '@/services/mockApi.ts'
import { ref } from 'vue'

const props = defineProps<{
  book: Book | null
  currentUser: User
}>()

// Form state
const newTitle = ref(props.book?.title)
const newIsbn = ref(props.book?.isbn)
const message = ref('')
const messageType = ref<'success' | 'error'>('success')
const loading = ref(false)

// Handle password change
async function handleSubmit() {
  message.value = ''

  // Validation
  if (!newTitle.value && !newIsbn.value) {
    message.value = 'Bitte Title oder Isbn angeben'
    messageType.value = 'error'
    return
  }

  loading.value = true
  try {
    let result
    if (props.book == null) {
      result = await createBookApi(newTitle.value ?? '', newIsbn.value ?? '')
    } else {
      result = await updateBookApi(props.book.id ?? -1, newTitle.value ?? '', newIsbn.value ?? '')
    }
    message.value = result.message
    messageType.value = result.success ? 'success' : 'error'
    //TODO: reload books, bei neu hinzugefügtem irgendwohin weiterleiten?
    if (result.success) {
      newTitle.value = props.book?.title
      newIsbn.value = props.book?.isbn
    }
  } catch (error) {
    message.value = 'Ein Fehler ist aufgetreten' + error
    messageType.value = 'error'
  } finally {
    loading.value = false
  }
}
async function deleteBook() {
  if (!confirm('Möchten Sie das Buch wirklich entfernen?')) {
    return
  }
  try {
    const result = await deleteBookApi(props.book!.id!)
    if (result.success) {
      //TODO: Bücher neu Laden
    }
    alert(result.message)
  } catch (error) {
    console.error('Error removing book:', error)
  }
}
</script>

<template>
  <div v-if="book && book.owner?.name != currentUser.name">
    <div>Titel</div>
    <div>{{ book.title }}</div>
    <div>Isbn</div>
    <div>{{ book.isbn }}</div>
  </div>
  <div v-else>
    <form @submit.prevent="handleSubmit">
      <input id="title" type="text" v-model="newTitle" placeholder="Titel eingeben" />
      <input id="isbn" type="text" v-model="newIsbn" placeholder="Isbn eingeben" />
      <button type="submit" :disabled="loading">
        {{ loading ? 'Ändere...' : 'Speichern' }}
      </button>
      <p v-if="message" :class="messageType">
        {{ message }}
      </p>
    </form>
    <button v-if="book?.id" @click="deleteBook()">löschen</button>
  </div>
</template>

<style scoped></style>
