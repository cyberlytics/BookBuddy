<script setup lang="ts">
import { type Book, createBookApi, deleteBookApi, updateBookApi } from '@/services/mockApi.ts'
import { ref } from 'vue'

const props = defineProps<{
  book: Book | null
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
  <div class="book-header-wrapper">
    <form @submit.prevent="handleSubmit" class="layout-column">
      <input id="title" type="text" v-model="newTitle" placeholder="Titel eingeben" />
      <input id="isbn" type="text" v-model="newIsbn" placeholder="Isbn eingeben" />
      <div class="layout-row space-between">
        <button type="submit" :disabled="loading" class="action-btn secondary">
          {{ loading ? 'Ändere...' : 'Speichern' }}
        </button>
        <button v-if="book?.id" @click="deleteBook()" class="action-btn danger">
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
      <p v-if="message" :class="messageType">
        {{ message }}
      </p>
    </form>
  </div>
</template>

<style scoped>
.book-header-wrapper{
  max-width:800px;
}
.space-between {
  justify-content: space-between;
}
</style>
