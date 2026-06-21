export interface User {
  name: string
  displayname: string
}

export interface Book {
  id?: number
  isbn: string | undefined
  title: string
  owner?: User
  borrower?:  User | undefined
  favorite?: boolean
}
// Mock data
const currentUser: User = {
  name: 'Max',
  displayname: 'MaxMustermann',
}

const timUser: User = {
  name: 'Tim',
  displayname: 'Timmmmmi',
}

const books: Book[] = [
  {
    isbn: '9781847245458',
    title: 'The Girl with the Dragon Tattoo',
    owner: currentUser,
    borrower: timUser,
    favorite: false,
  },
  {
    isbn: '9780345391803',
    title: "The Hitchhiker's Guide to the Galaxy",
    owner: currentUser,
    borrower: undefined,
    favorite: true,
  },
  {
    isbn: '9780307588364',
    title: 'Gone Girl',
    owner: timUser,
    borrower: currentUser,
    favorite: false,
  },
  {
    isbn: '9780756404741',
    title: 'The Name of the Wind',
    owner: timUser,
    borrower: undefined,
    favorite: true,
  },
]


// Simulate API delay
const delay = (ms: number) => new Promise(resolve => setTimeout(resolve, ms))

/**
 * Get current user profile
 */
export async function getCurrentUserApi(): Promise<User> {
  await delay(300) // Simulate network delay
  return { ...currentUser }
}

/**
 * Get books
 */
export async function getBooksApi(): Promise<Book[]> {
  await delay(300) // Simulate network delay
  return { ...books }
}

/**
 * Update a book
 */
export async function updateBookApi(bookid: number, title:string, isbn:string): Promise<{ success: boolean; book: Book, message:string }> {
  await delay(300)
  const book: Book = {
    title: title,
    isbn: isbn,
    borrower: undefined,
    favorite: true,
    owner: {name: "bla", displayname: "bla"},
  }
  return {success:true, book: book, message: "Buch geändert"}
}

/**
 *get Detail information for a book
 */
export async function getBookApi(id:number): Promise<Book> {
  await delay(300) // Simulate network delay
  return {
    isbn: '9780756404741',
    title: 'The Name of the Wind',
    owner: currentUser,
    borrower: undefined,
    favorite: true,
  }
}

/**
 * create a new book
 */
export async function createBookApi(
  title: string,
  isbn: string,
): Promise<{ success: boolean; book: Book; message: string }> {
  await delay(300) // Simulate network delay
  const book: Book = {
    title: title,
    isbn: isbn,
    borrower: undefined,
    favorite: true,
    owner: { name: 'bla', displayname: 'bla' },
  }
  return { success: true, book: book, message: 'Buch hinzugefügt' }
}

/**
 * delete a book
 */
export async function deleteBookApi(bookId: number): Promise<{ success: boolean; message: string }> {
  await delay(300)
  return { success: true, message: 'Buch gelöscht' }
}

/**
 * loand a book
 */
export async function loanBookApi(bookId: number, username: string): Promise<{ success: boolean; message: string }> {
  await delay(300)
  return { success: true, message: "Buch ausgeliehen" }
}

/**
 * return a loaned book
 */
export async  function returnBookApi(bookId: number): Promise<{ success: boolean }> {
  await delay(300)
  return { success: true }
}

export async function markeBookApi(bookId: number): Promise<{ success: boolean }> {
  await delay(300)
  return { success: true }
}
