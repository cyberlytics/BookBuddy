import { defineStore } from 'pinia'
import type { User } from '@/types'
import { computed, ref } from 'vue'
import { fetchFriends, fetchMe } from '@/services/api'

export const useUserStore = defineStore('user', () => {
  const currentUser = ref<User>()
  const friends = ref<User[]>([])
  const users = computed<User[]>(() =>
    currentUser.value ? [...friends.value, currentUser.value] : [],
  )

  const loaded = ref(false)
  let inFlight: Promise<void> | null = null

  async function reloadUsers() {
    try {
      const [me, friendList] = await Promise.all([fetchMe(), fetchFriends()])
      currentUser.value = me
      friends.value = friendList
      loaded.value = true
    } catch (error) {
      console.error(error)
    }
  }

  function loadUsers() {
    if (loaded.value) return Promise.resolve()

    if (!inFlight) {
      inFlight = reloadUsers().finally(() => {
        inFlight = null
      })
    }

    return inFlight
  }

  return { currentUser, friends, users, loadUsers, reloadUsers }
})