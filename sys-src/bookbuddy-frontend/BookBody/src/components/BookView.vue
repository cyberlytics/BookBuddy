<script setup lang="ts">
import BookActions from '@/components/BookActions.vue'
import BookDetails from '@/components/BookDetails.vue'
import type { Book, User } from '@/types'
import BookHeader from '@/components/bookHeader.vue'
import { ref } from 'vue'

defineProps<{
  book: Book
  currentUser?: User
}>()

const editing = ref<boolean>(false)
</script>

<template>
  <div v-if="currentUser && book" class="book-layout-wrapper">
    <img v-if="book.isbn" :src="book.cover" :alt="book.title" loading="lazy" />
    <div class="layout-column">
      <div class="layout-row">
        <h2>{{ book.title }}</h2>
        <button v-if="book.owner?.username == currentUser.username" @click=" () =>{editing = !editing}" class="action-btn" title="Bearbeiten">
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
            <path d="M17 3a2.85 2.83 0 1 1 4 4L7.5 20.5 2 22l1.5-5.5Z" />
          </svg>
        </button>
      </div>
      <BookHeader v-if="editing" :book="book" class="profile-section"></BookHeader>
      <BookDetails v-if="book && book.isbn" :isbn="book.isbn" :book-description="book.description" class="profile-section"></BookDetails>
      <BookActions
        v-if="book"
        :book="book"
        :currentUser="currentUser"
        class="profile-section"
      ></BookActions>
    </div>
  </div>
  <div v-else>Daten laden ...</div>
</template>

<style scoped>
.book-layout-wrapper {
  display: flex;
  flex-direction: row;
  gap: 30px;
  align-items: flex-start;
  flex-wrap: wrap;
}

.profile-section {
  padding: 24px 0;
  border-bottom: 1.2px solid var(--color);

  display: flex;
  flex-direction: column;
}

.profile-section:last-child {
  border-bottom: none;
}
</style>
