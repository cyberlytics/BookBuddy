import { defineStore } from 'pinia'
import type { Genre, User } from '@/types'
import { computed, ref } from 'vue'
import {
  type FriendResponse as UserGenereated,
  FriendsApi,
} from '@/generated-api'

export const useUserStore = defineStore('user', ()=> {
  const currentUser = ref<User>()
  const friends = ref<User[]>()
  const users = computed<User[]>((): User[] => {
    return currentUser.value && friends.value ? [...friends.value, currentUser.value] : []
  })

  //TODO: Funktion für neu Laden (reloadUser) und bei loadUser nur laden, wnen user undefinied
  async function loadUsers() {
    const api = new FriendsApi()
    //TODO: vorher currentUser laden!
    //TODO: in Users müsste auch currentUser mit drinnen sein
    currentUser.value = { id: 1, username: 'me', displayName: 'me' }

    try {
      const sourceFriends = await api.usersUseridFriendsGet({ userid: currentUser.value!.id })
      //TODO: Prüfen ob richtig gemappt wird
      friends.value = sourceFriends as unknown as User[]
      friends.value = usertests
      console.log(users.value)
    } catch (error) {
      console.error(error)
    }
  }
  return { currentUser, friends, users, loadUsers }
})

const usertests = [
  { id: 1, username: 'lea_sdfsdfsdf', displayName: 'Lea' },
{ id: 2, username: 'tim_fdsfsdf', displayName: 'Tim' },
 { id: 3, username: 'karin_sdfsdf', displayName: 'Karin' },
 { id: 4, username: 'tom_fsdf', displayName: 'Tom' },
]
