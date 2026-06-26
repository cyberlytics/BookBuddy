<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { fetchBookDetails } from '@/services/api.ts'

const props = defineProps<{ isbn: string; bookDescription?: string| null }>()
const bookDetails = ref()
const loadingBookDetails = ref(true)

// Load book detail
async function loadBookDetails() {
  loadingBookDetails.value = true
  await fetchBookDetails(props.isbn)
    .then((data) => {
      bookDetails.value = data
    })
    .catch((error) => {
      console.error('Fehler beim Abrufen der Daten:', error)
    })
    .finally(() => {
      loadingBookDetails.value = false
    })
}

// Load data on mount
onMounted(() => {
  loadBookDetails()
})
</script>

<template>
  <div v-if="loadingBookDetails">Lade Buchdetails ...</div>
  <div v-else-if="bookDetails == undefined">Keine Buchdetails ladbar</div>
  <div v-else class="layout-column">
    <h3 v-if="bookDetails?.data?.subtitle">
      {{ bookDetails?.data?.subtitle }}
    </h3>
    <div v-if="bookDetails?.data?.authors">von {{ bookDetails?.data?.authors[0]?.name }}</div>
    <div v-if="bookDescription">
      {{ bookDescription }}
    </div>
    <div v-else-if="bookDetails?.details?.details?.description">
      {{ bookDetails?.details?.details?.description?.value }}
    </div>
    <div v-if="bookDetails?.data?.excerpts" class="quote">
      "{{ bookDetails?.data?.excerpts[0]?.text }}"
    </div>
    <div v-if="bookDetails?.publishDates">Erscheinungsjahr: {{ bookDetails?.publishDates[0] }}</div>
    <div v-if="bookDetails?.data?.number_of_pages">
      Seitenanzahl: {{ bookDetails?.data?.number_of_pages }}
    </div>
    <div v-if="bookDetails?.details?.details?.series">
      Serie: {{ bookDetails?.details?.details?.series[0] }}
    </div>
  </div>
</template>

<style scoped>
.quote {
  align-self: center;
  font:
    italic 16px/1.05 'late-serif-variable',
    sans-serif;
  margin: 12px 0 12px 0;
}
div {
  max-width: 500px;
}
</style>
