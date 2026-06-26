<script setup lang="ts">
import { onMounted, onBeforeUnmount } from 'vue'
import { closeOverlay } from '@/composables/useOverlay'

// Close overlay with Escape
const onKey = (e: KeyboardEvent) => {
  if (e.key === 'Escape') closeOverlay()
}

onMounted(() => window.addEventListener('keydown', onKey))
onBeforeUnmount(() => window.removeEventListener('keydown', onKey))
</script>

<template>
  <Teleport to="body">
    <div class="app-overlay" @click.self="closeOverlay">
      <button class="overlay-close" type="button" aria-label="Schließen" @click="closeOverlay">
        <svg viewBox="0 0 24 24"><path d="M18 6 6 18M6 6l12 12" /></svg>
      </button>
      <div class="overlay-content">
        <slot />
      </div>
    </div>
  </Teleport>
</template>

<style scoped>
.overlay-content {
  overflow: auto;
  width: 100%;
  height: 100%;
  justify-content: center;
  display: grid;
}
</style>
