// /**
//  * Mock API Service for user profile and friends management
//  * This service simulates API calls and can be replaced with real API later
//  */
//
// // Data models
// export interface User {
//   name: string
//   displayname: string
// }
//
// // Mock data
// const currentUser: User = {
//   name: 'Max',
//   displayname: 'MaxMustermann',
// }
//
// const friends: User[] = [
//   { name: 'ani3', displayname: 'AnnaSchmnamet' },
//   { name: 'pe3', displayname: 'PeterMueller' },
//   { name: 'delphin', displayname: 'LisaWeber' },
// ]
//
// // Simulate API delay
// const delay = (ms: number) => new Promise(resolve => setTimeout(resolve, ms))
//
// /**
//  * Get current user profile
//  */
// export async function getCurrentUserApi(): Promise<User> {
//   await delay(300) // Simulate network delay
//   return { ...currentUser }
// }
//
// /**
//  * Update current user's password
//  */
// export async function updatePasswordApi(oldPassword: string, newPassword: string): Promise<{ success: boolean; message: string }> {
//   await delay(500) // Simulate network delay
//
//   if (newPassword.length < 6) {
//     return { success: false, message: 'Neues Passwort muss mindestens 6 Zeichen lang sein' }
//   }
//
//   return { success: true, message: 'Passwort erfolgreich geändert' }
// }
//
// /**
//  * Get list of friends
//  */
// export async function getFriendsApi(): Promise<User[]> {
//   await delay(300) // Simulate network delay
//   return [...friends]
// }
//
// /**
//  * Add a new friend by name
//  */
// export async function addFriendApi(
//   name: string,
// ): Promise<{ success: boolean; message: string; friend?: User }> {
//   await delay(500) // Simulate network delay
//
//   // Check if friend already exists
//   if (friends.some((f) => f.name === name)) {
//     return { success: false, message: 'Dieser Benutzer ist bereits ein Freund' }
//   }
//
//   // Check if trying to add oneself
//   if (name === currentUser.name) {
//     return { success: false, message: 'Du kannst dich nicht selbst als Freund hinzufügen' }
//   }
//
//   const newFriend: User = {
//     name: name,
//     displayname: name,
//   }
//
//   friends.push(newFriend)
//   return { success: true, message: 'Freund erfolgreich hinzugefügt', friend: newFriend }
// }
//
// /**
//  * Remove a friend by Name
//  */
// export async function removeFriendApi(friendName: string): Promise<{ success: boolean; message: string }> {
//   await delay(300) // Simulate network delay
//
//   const index = friends.findIndex((f) => f.name === friendName)
//   if (index === -1) {
//     return { success: false, message: 'Freund nicht gefunden' }
//   }
//
//   friends.splice(index, 1)
//   return { success: true, message: 'Freund erfolgreich entfernt' }
// }
//
// /**
//  * Update a user's displayname (works for both current user and friends)
//  */
// export async function updateDisplaynameApi(name: string, newDisplayname: string): Promise<{ success: boolean; message: string; user?: User }> {
//   await delay(300) // Simulate network delay
//
//   if (!newDisplayname || newDisplayname.trim().length === 0) {
//     return { success: false, message: 'Anzeigename darf nicht leer sein' }
//   }
//
//   // Check if it's the current user
//   if (name === currentUser.name) {
//     currentUser.displayname = newDisplayname.trim()
//     return {
//       success: true,
//       message: 'Anzeigename erfolgreich aktualisiert',
//       user: currentUser,
//     }
//   }
//
//   // Check if it's a friend
//   const friend = friends.find(f => f.name === name)
//   if (friend) {
//     friend.displayname = newDisplayname.trim()
//     return {
//       success: true,
//       message: 'Benutzername erfolgreich aktualisiert',
//       user: currentUser,
//     }
//   }
//
//   return { success: false, message: 'Benutzer nicht gefunden' }
// }
