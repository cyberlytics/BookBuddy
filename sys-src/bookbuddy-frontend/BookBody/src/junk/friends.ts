// import { getFriendsApi, removeFriendApi, addFriendApi, type User } from '@/services/mockApi.ts'
//
// let friends : User[] = []
//
// export async function deleteFriend(friendName: string) {
//   if (!confirm('Möchten Sie diesen Freund wirklich entfernen?')) {
//     return
//   }
//   try {
//     const result = await removeFriendApi(friendName)
//     if (result.success) {
//       friends = friends.filter((f) => f.name !== friendName)
//     }
//     alert(result.message)
//   } catch (error) {
//     console.error('Error removing friend:', error)
//   }
// }
//
// export async function addFriend(friendName: string): Promise<{ message: string; success: boolean }> {
//   try {
//     const result = await addFriendApi(friendName.trim())
//       if (result.success &&result.friend) {
//         friends.push(result.friend)
//         return { message: result.message, success: true }
//     }
//   } catch (error) {
//     return {message: 'Ein Fehler ist aufgetreten' + error, success: false}
//   }
//   return {message:"", success: false}
// }
//
// export async function getFriends(): Promise<User[]> {
//   if (friends.length === 0) {
//     try {
//       friends = (await getFriendsApi()) ?? []
//     } catch (error) {
//       console.error('Error loading friends:', error)
//     }
//   }
//   return friends
// }
