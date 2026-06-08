<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { type Book, getBook, type User } from '@/services/mockApi.ts'
import { bookUrl, coverUrl } from '@/data/books.ts'

const props = defineProps<{
  bookIsbn: string
  user: User
}>()
const book = ref<Book>()
const bookDetails = ref()
const loadingBookDetails = ref(true)

// Load book detail
async function loadBookDetails() {
  loadingBookDetails.value = true
  await fetch(bookUrl(props.bookIsbn))
    .then((response) => {
      if (!response.ok) {
        throw new Error('Netzwerkantwort war nicht ok')
      }
      return response.json()
    })
    .then((data) => {
      bookDetails.value = data.records[data.items[0].fromRecord]
      console.log(bookDetails.value)
    })
    .catch((error) => {
      console.error('Fehler beim Abrufen der Daten:', error)
    })
  try {
    book.value = await getBook(props.bookIsbn)
  } catch (error) {
    console.error('Error loading user:', error)
  } finally {
    loadingBookDetails.value = false
  }
}

// Load data on mount
onMounted(() => {
  loadBookDetails()
})
</script>

<template>
    <div>Titel</div>
    <div>{{ book?.title }}</div>
    <div>Isbn</div>
    <div>{{ book?.isbn }}</div>
  <img v-if="book?.isbn" :src="coverUrl(book.isbn)" :alt="book.title" loading="lazy" />
  <div v-else class="book-no-cover" />
  <div v-if="loadingBookDetails">Lade Buchdetails ...</div>
  <div v-else>
    <div>Serie</div>
    <div>{{ bookDetails.details.details.series[0] }}</div>
    <div>Klappentext</div>
    <div>{{ bookDetails.details.details.description }}</div>
    <div>Datum</div>
    <div>{{ bookDetails.publishDates[0] }}</div>
    <div>Subtitle</div>
    <div>{{ bookDetails.data.subtitle }}</div>
    <div>Autor</div>
    <div>{{ bookDetails.data.authors[0].name }}</div>
    <div>Seitenanzahl</div>
    <div>{{ bookDetails.data.number_of_pages }}</div>
    <div>Zitat</div>
    <div>{{ bookDetails.data.excerpts[0].text }}</div>
  </div>

  <!--Kommentar-->
  <!--TODO: von, ausleihen, stern-->
  <!--TODO: verliehen an, zurückbekommen/verleiehn, löschen-->
</template>

<style scoped></style>
