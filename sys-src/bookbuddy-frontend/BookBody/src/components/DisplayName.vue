<script setup lang="ts">
import { ref } from 'vue'
import { updateDisplayname } from '@/services/mockApi'

// Props
const props = defineProps<{
  name: string
  displayname: string
}>()

// Emits
const emit = defineEmits<{
  (e: 'update:displayname', value: string): void
}>()

// Edit state
const editing = ref(false)
const newDisplayname = ref('')
const message = ref('')
const messageType = ref<'success' | 'error'>('success')
const saving = ref(false)

// Start editing
function startEdit() {
  editing.value = true
  newDisplayname.value = props.displayname ?? ''
  message.value = ''
}

// Cancel editing
function cancelEdit() {
  editing.value = false
  newDisplayname.value = ''
  message.value = ''
}

// Save new displayname
async function saveDisplayname() {
  message.value = ''

  if (!newDisplayname.value.trim()) {
    message.value = 'Anzeigename darf nicht leer sein'
    messageType.value = 'error'
    return
  }

  if (newDisplayname.value === props.displayname) {
    cancelEdit()
    return
  }

  saving.value = true
  try {
    const result = await updateDisplayname(props.name, newDisplayname.value)
    message.value = result.message
    messageType.value = result.success ? 'success' : 'error'

    if (result.success) {
      emit('update:displayname', newDisplayname.value)
      cancelEdit()
    }
  } catch (error) {
    message.value = 'Ein Fehler ist aufgetreten' + error
    messageType.value = 'error'
  } finally {
    saving.value = false
  }
}
</script>

<template>
  <!-- View mode -->
  <div v-if="!editing">
    <span>{{ props.displayname }}</span>
    <button @click="startEdit">Bearbeiten</button>
  </div>

  <!-- Edit mode -->
  <div v-else>
    <input type="text" v-model="newDisplayname" placeholder="Neuer Anzeigename" />
    <button @click="saveDisplayname" :disabled="saving">
      {{ saving ? 'Speichere...' : 'Speichern' }}
    </button>
    <button @click="cancelEdit">Abbrechen</button>
  </div>

  <!-- Message -->
  <p v-if="message" :class="messageType">
    {{ message }}
  </p>
</template>

<style scoped>
/* No CSS as requested - only HTML and JS */
</style>
