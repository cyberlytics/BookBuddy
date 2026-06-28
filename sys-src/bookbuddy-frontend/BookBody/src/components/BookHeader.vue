<script setup lang="ts">
import { ref } from 'vue'
import { fetchBookIdDelete, fetchBookIdPatch, fetchBookPost, fetchIsbnLookup } from '@/services/api.ts'
import { useBookStore } from '@/stores/books.ts'
import type { Book } from '@/types'
import type { CreateBookRequest, UpdateBookRequest } from '@/generated-api'

const props = defineProps<{
  book: Book | null
}>()

const bookStore = useBookStore()

// Form state
const newTitle = ref(props.book?.title)
const newAuthor = ref(props.book?.author)
const newGenreId = ref(props.book?.genreId ?? -1)
const newIsbn = ref(props.book?.isbn)
const newDescription = ref(props.book?.description)
const message = ref('')
const messageType = ref<'success' | 'error'>('success')
const loading = ref(false)
const isbnLoading = ref(false)

async function lookupIsbn() {
  if (!newIsbn.value) return
  isbnLoading.value = true
  try {
    const result = await fetchIsbnLookup(newIsbn.value)
    if (result.title) newTitle.value = result.title
    if (result.author) newAuthor.value = result.author
  } catch {
    message.value = 'ISBN nicht gefunden'
    messageType.value = 'error'
  } finally {
    isbnLoading.value = false
  }
}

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
    if (props.book == null) {
      // auto-lookup title/author/cover from Open Library if ISBN given but no title
      if (newIsbn.value && !newTitle.value) {
        try {
          const lookup = await fetchIsbnLookup(newIsbn.value)
          if (lookup.title) newTitle.value = lookup.title
          if (lookup.author && !newAuthor.value) newAuthor.value = lookup.author
        } catch { /* lookup failed, proceed without */ }
      }

      const newBook: CreateBookRequest = {
        title: newTitle.value ?? '',
        author: newAuthor.value ?? '',
        isbn: newIsbn.value ?? null,
        description: newDescription.value ?? null,
        cover: newIsbn.value
          ? 'https://covers.openlibrary.org/b/isbn/' + newIsbn.value + '-L.jpg'
          : '',
        isMarked: false,
      }
      newBook.genreId = newGenreId.value == -1 ? undefined : newGenreId.value
      if (newBook.title == null) {
        newBook.title = newAuthor.value ?? ''
      }
      if (newBook.author == null) {
        newBook.author = newAuthor.value ?? ''
      }
      await fetchBookPost(newBook).then(() => {
        message.value = 'Buch wurde erstellt'
        messageType.value = 'success'
        newTitle.value = props.book?.title
        newIsbn.value = props.book?.isbn
        bookStore.reloadBooks()
      })
    } else {
      const changedBook: UpdateBookRequest = {}
      if (newTitle.value != props.book?.title) changedBook.title = newTitle.value
      if (newAuthor.value != props.book?.author) changedBook.author = newAuthor.value
      if (newDescription.value != props.book?.description) changedBook.description = newDescription.value
        changedBook.description = newDescription.value
      if (newIsbn.value != props.book?.isbn) {
        changedBook.isbn = newIsbn.value
        changedBook.cover = 'https://covers.openlibrary.org/b/isbn/' + newIsbn.value + '-L.jpg'
      }
      if (newGenreId.value != props.book?.genreId) {
        changedBook.genreId = newGenreId.value == -1 ? undefined : newGenreId.value
      }
      await fetchBookIdPatch(props.book.id, changedBook).then(() => {
        message.value = 'Buch wurde gespeichert'
        messageType.value = 'success'
        newTitle.value = props.book?.title
        newIsbn.value = props.book?.isbn
        bookStore.reloadBooks()
      })
    }
  } catch (error) {
    message.value = 'Ein Fehler ist aufgetreten' + error
    messageType.value = 'error'
  } finally {
    loading.value = false
  }
}
//delete Book
async function deleteBook() {
  if (!confirm('Möchten Sie das Buch wirklich entfernen?')) {
    return
  }
  try {
    await fetchBookIdDelete(props.book!.id!).then(() => {
      bookStore.reloadBooks()
      alert('Buch wurde gelöscht')
    })
  } catch (error) {
    alert('Fehler beim Löschen:' + error)
  }
}
</script>

<template>
  <div class="book-header-wrapper">
    <form @submit.prevent="handleSubmit" class="layout-column">
      <h3>Pflicht:</h3>
      <div class="layout-row">
        <label for="title">Title</label>
        <input id="title" type="text" v-model="newTitle" placeholder="Titel eingeben" />
      </div>
      <div class="layout-row">
        <div>oder</div>
        <label for="isbn">Isbn</label>
        <input id="isbn" type="text" v-model="newIsbn" placeholder="Isbn eingeben" />
        <button type="button" class="standard-btn secondary" :disabled="isbnLoading || !newIsbn" @click="lookupIsbn">
          {{ isbnLoading ? '...' : 'Suchen' }}
        </button>
      </div>
      <h3>Optional:</h3>
      <div class="layout-row">
        <label for="author">Autor*in</label>
        <input id="author" type="text" v-model="newAuthor" placeholder="Autor*in eingeben" />
      </div>
      <div class="layout-row">
        <label for="description">Beschreibung</label>
        <textarea
          id="description"
          type="text"
          v-model="newDescription"
          placeholder="Beschreibung eingeben"
        />
      </div>
      <div class="layout-row">
        <label for="genre">Genre</label>
        <select id="genre" v-model="newGenreId">
          <option disabled value="-1">Wähle ein Genre</option>
          <option v-for="genre in bookStore.genres" :key="genre.id" :value="genre.id">
            {{ genre.name }}
          </option>
        </select>
      </div>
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
.book-header-wrapper {
  max-width: 800px;
}
.space-between {
  justify-content: space-between;
}

input[type='password'],
input[type='text'],
textarea {
  flex-grow: 1;
}
</style>
