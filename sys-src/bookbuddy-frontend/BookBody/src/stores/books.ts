import { defineStore } from 'pinia'
import { ref } from 'vue'
import { type Book, BookApi } from '@/generated-api'

export const useBookStore = defineStore('book', () => {
  const books = ref<Book[]>()
  async function loadBooks() {
    const api = new BookApi()

    try {
      books.value = await api.booksGet()
      console.log(books.value)
    } catch (error) {
      console.error(error)
    }
  }

  return { books, loadBooks }
})

