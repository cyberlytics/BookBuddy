<script setup lang="ts">
import { ref } from 'vue'
import { useUserStore } from '@/stores/user.ts'
import { fetchMePatch } from '@/services/api.ts'

const props = defineProps(['user'])
const userStore = useUserStore()

// Edit state
const editing = ref(false)
const newDisplayname = ref('')
const message = ref('')
const messageType = ref<'success' | 'error'>('success')
const saving = ref(false)

// Start editing
function startEdit() {
  editing.value = true
  newDisplayname.value = props.user.displayName ?? ''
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

  if (newDisplayname.value === props.user.displayName) {
    cancelEdit()
    return
  }

  saving.value = true
  try {
    if (props.user.id == userStore.currentUser?.id) {
      await fetchMePatch(undefined, newDisplayname.value).then(async () => {
        message.value = 'Neuer Anzeigename gespeichert.'
        messageType.value = 'success'
        await userStore.reloadUsers()
        cancelEdit()
      })
    } else {
      //TODO: FREUNDE ANZEIGENAME ÄNDERN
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
  <div>
    <!-- View mode -->
    <div v-if="!editing" class="layout-row">
      <div class="layout-coloumn">
        <strong class="title">{{ user.displayName }}</strong>
        <div class="owner">@{{ user.username }}</div>
      </div>
      <div class="layout-row">
        <button @click="startEdit" class="action-btn" title="Bearbeiten">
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
    </div>

    <!-- Edit mode -->
    <div v-else class="layout-row">
      <input type="text" v-model="newDisplayname" placeholder="Neuer Anzeigename" />
      <div class="layout-row">
        <button
          @click="saveDisplayname"
          :disabled="saving"
          class="action-btn secondary"
          title="Speichern"
        >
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
            <path d="M19 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h11l5 5v11a2 2 0 0 1-2 2z" />
            <polyline points="17 21 17 13 7 13 7 21" />
            <polyline points="7 3 7 8 15 8" />
          </svg>
        </button>
        <button @click="cancelEdit" class="action-btn" title="Abbrechen">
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
            <line x1="18" y1="6" x2="6" y2="18" />
            <line x1="6" y1="6" x2="18" y2="18" />
          </svg>
        </button>
      </div>
    </div>

    <!-- Message -->
    <p v-if="message" :class="messageType">
      {{ message }}
    </p>
  </div>
</template>

<style scoped></style>
