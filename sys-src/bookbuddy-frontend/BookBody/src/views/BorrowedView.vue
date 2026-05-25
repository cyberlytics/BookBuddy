<script setup lang="ts">
// TODO: once books have a `borrowedBy` field (or a separate loans collection),
// filter here to show only books currently lent out.
</script>

<template>
  <div class="section">
    <h2 class="section-title">Ausgeliehen</h2>
    <div class="empty">
      Noch keine ausgeliehenen Bücher – füge ein <code>borrowedBy</code>-Feld zum
      Datenmodell hinzu, um diese Ansicht zu befüllen.
    </div>
  </div>
</template>
