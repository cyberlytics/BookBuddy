<script setup lang="ts">
import type { Book, User } from '@/services/mockApi.ts'
import { computed, ref } from 'vue'
import BookView from '@/components/bookView.vue'

const currentUser: User = {
  name: 'Max',
  displayname: 'MaxMustermann',
}
const otherUser: User = {
  name: 'Lea',
  displayname: 'Lea',
}

const bookMock = ref<Book>({
  id: 1,
  isbn: '9781847245458',
  title: 'The Girl with the Dragon Tattoo',
  owner: currentUser,
  borrower: otherUser,
  favorite: false,
})

const book = computed(() => {
  return addBook.value ? bookMock.value : undefined
})

function changeOwner() {
  if (bookMock.value.owner.name == currentUser.name) {
    bookMock.value.owner = otherUser
  } else {
    bookMock.value.owner = currentUser
  }
}

const addBook = ref<boolean>(false)
</script>

<template>
  <button @click="changeOwner()">
    {{ bookMock.owner.name == currentUser.name ? 'fremdes Buch' : 'eigenes Buch' }}
  </button>
  <button @click="addBook = !addBook">{{ addBook ? 'Buch hinzufügen' : 'Buch anzeigen' }}</button>
  <BookView :book="book"></BookView>
</template>

<style scoped></style>
