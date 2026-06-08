import { getCurrentUserApi, type User } from '@/services/mockApi.ts'

let currentUser: User | undefined = undefined


export async function getUser(): Promise<User  | undefined> {
  if (currentUser == undefined) {
    try {
      currentUser = (await getCurrentUserApi()) ?? []
    } catch (error) {
      console.error('Error loading friends:', error)
    }
  }
  return currentUser
}
