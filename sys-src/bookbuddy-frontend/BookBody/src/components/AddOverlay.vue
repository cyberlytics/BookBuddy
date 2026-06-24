<script setup lang="ts">
import AppOverlay from './AppOverlay.vue'
import BookHeader from '@/components/bookHeader.vue'
</script>

<template>
  <AppOverlay>
    <div class="layout-column">
      <h1>Buch hinzufügen</h1>
      <BookHeader :book="null"></BookHeader>
    </div>
  </AppOverlay>
</template>
