import { defineStore } from 'pinia'
import type { Genre, User } from '@/types'
import { computed, ref } from 'vue'
import {
  type FriendResponse as UserGenereated,
  FriendsApi,
} from '@/generated-api'

export const useUserStore = defineStore('user', ()=> {
  const currentUser = ref<User>()
  const friends = ref<User[]>([])
  const users = computed<User[]>((): User[] => {
    return currentUser.value && friends.value ? [...friends.value, currentUser.value] : []
  })

  async function reloadUsers() {
    const api = new FriendsApi()
    //TODO: vorher currentUser laden!
    currentUser.value = { id: 1, username: 'lea_sdfsdfsdf', displayName: 'Lea' }

    try {
      //TODO: Friends laden wenn Testdaten durch Api
      //const sourceFriends = await api.usersUseridFriendsGet({ userid: currentUser.value!.id })
      //TODO: Prüfen ob richtig gemappt wird
      //friends.value = sourceFriends as unknown as User[]
      friends.value = usertests
      console.log(users.value)
    } catch (error) {
      console.error(error)
    }
  }
  async function loadUsers() {
    if (friends.value.length < 1 || !currentUser.value) {
      await reloadUsers()
    }
  }
  return { currentUser, friends, users, loadUsers, reloadUsers }
})

const usertests = [
{ id: 2, username: 'tim_fdsfsdf', displayName: 'Tim' },
 { id: 3, username: 'karin_sdfsdf', displayName: 'Karin' },
 { id: 4, username: 'tom_fsdf', displayName: 'Tom' },
]
