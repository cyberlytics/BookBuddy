import { describe, expect, it, vi } from 'vitest'
import { createApp } from 'vue'
import { createPinia, setActivePinia } from 'pinia'
import { mount } from '@vue/test-utils'
import BookActions from '../../components/BookActions.vue'
import type { Book, User } from '../../types'
import type { UpdateBookRequest } from '../../generated-api'
import { useUserStore } from '../../stores/user'

vi.mock('@/services/api', () => ({
  fetchBookIdPatch: vi.fn().mockImplementation((id: number, book: UpdateBookRequest) => {
    return Promise.resolve(undefined)
  }),
  fetchGenres: vi.fn().mockResolvedValue([]),
  fetchBooks: vi.fn().mockResolvedValue([]),
  fetchFriends: vi
    .fn()
    .mockResolvedValue([{ id: 2, username: 'friend user', displayName: 'Friend User' }]),
  fetchMe: vi.fn().mockResolvedValue({ id: 1, username: 'testuser', displayName: 'Test User' }),
  fetchBookLoanPost: vi.fn().mockImplementation((id: number, userId: number) => {
    return Promise.resolve(undefined)
  }),
  fetchBookLoanDelete: vi.fn().mockImplementation((id: number) => Promise.resolve(undefined)),
}))

describe('BookActions', () => {
  const mockCurrentUser: User = { id: 1, username: 'testuser', displayName: 'Test User' }
  const mockFriendUser: User = { id: 2, username: 'friend user', displayName: 'Friend User' }
  const mockBook: Book = {
    id: 1,
    owner: mockCurrentUser,
    title: "TestTitle",
    author: "TestAuthor",
    isbn: "TestIsbn",
    description: "TestDescription",
    genreId: 0,
    cover: "TestCover",
    loanTo:null,
    isMarked: false,}
  const app = createApp({})
  const pinia = createPinia()
  app.use(pinia)
  setActivePinia(pinia)
  const userStore = useUserStore()

  it('can marke book if it isn´t marked and own book', async () => {
    mockBook.owner = mockCurrentUser
    mockBook.isMarked = false
    const { fetchBookIdPatch } = await import('../../services/api')
    const wrapper = mount(BookActions, {
      global: { stubs: { teleport: true } },
      props: { book: mockBook, currentUser: mockCurrentUser },
    })
    await wrapper.find('button[title="Merken"]').trigger('click')
    expect(fetchBookIdPatch).toHaveBeenCalledWith(1, {
      isMarked: true,
    })
  })

  it('can marke book if it isn´t marked and foreign book', async () => {
    mockBook.owner = mockFriendUser
    mockBook.isMarked = false
    const { fetchBookIdPatch } = await import('../../services/api')
    const wrapper = mount(BookActions, {
      global: { stubs: { teleport: true } },
      props: { book: mockBook, currentUser: mockCurrentUser },
    })
    await wrapper.find('button[title="Merken"]').trigger('click')
    expect(fetchBookIdPatch).toHaveBeenCalledWith(1, {
      isMarked: true,
    })
  })

  it('can remove mark from book if it is marked', async () => {
    mockBook.owner = mockFriendUser
    mockBook.isMarked = true
    const { fetchBookIdPatch } = await import('../../services/api')
    const wrapper = mount(BookActions, {
      global: { stubs: { teleport: true } },
      props: { book: mockBook, currentUser: mockCurrentUser },
    })
    await wrapper.find('button[title="Merken"]').trigger('click')
    expect(fetchBookIdPatch).toHaveBeenCalledWith(1, {
      isMarked: false,
    })
  })

  it('can loan own book', async () => {
    userStore.friends = [mockFriendUser]
    mockBook.owner = mockCurrentUser
    mockBook.loanTo = null
    const { fetchBookLoanPost } = await import('../../services/api')
    const wrapper = mount(BookActions, {
      global: { stubs: { teleport: true } },
      props: { book: mockBook, currentUser: mockCurrentUser },
    })
    await wrapper.find('#friend').setValue(2)
    await wrapper.find('form').trigger('submit.prevent')
    expect(wrapper.text()).toContain('Buch verliehen')
  })

  it('can´t loan own book if it is already loaned ', async () => {
    userStore.friends = [mockFriendUser]
    mockBook.owner = mockCurrentUser
    mockBook.loanTo = mockFriendUser
    const wrapper = mount(BookActions, {
      global: { stubs: { teleport: true } },
      props: { book: mockBook, currentUser: mockCurrentUser },
    })
    expect(wrapper.find('button[title="Verleihen"]').exists()).toBe(false)
  })

  it('can loan foreign book', async () => {
    mockBook.owner = mockFriendUser
    mockBook.loanTo = null
    const { fetchBookLoanPost } = await import('../../services/api')
    const wrapper = mount(BookActions, {
      global: { stubs: { teleport: true } },
      props: { book: mockBook, currentUser: mockCurrentUser },
    })
    await wrapper.find('button[title="Ausleihen"]').trigger('click')
    expect(fetchBookLoanPost).toHaveBeenCalledWith(1, 1)
  })

  it('can´t loan foreign book if it is already loaned', async () => {
    mockBook.owner = mockFriendUser
    mockBook.loanTo = mockFriendUser
    const wrapper = mount(BookActions, {
      global: { stubs: { teleport: true } },
      props: { book: mockBook, currentUser: mockCurrentUser },
    })
    const button = wrapper.find('button[title="Ausleihen"]')
    expect(button.attributes('disabled')).toBeDefined()
  })

  it('can return loaned own book', async () => {
    mockBook.owner = mockCurrentUser
    mockBook.loanTo = mockFriendUser
    const { fetchBookLoanDelete } = await import('../../services/api')
    const wrapper = mount(BookActions, {
      global: { stubs: { teleport: true } },
      props: { book: mockBook, currentUser: mockCurrentUser },
    })
    await wrapper.find('button[title="Zurückbekommen"]').trigger('click')
    expect(fetchBookLoanDelete).toHaveBeenCalledWith(1)
  })

  it('can return loaned foreign book', async () => {
    mockBook.owner = mockFriendUser
    mockBook.loanTo = mockCurrentUser
    const { fetchBookLoanDelete } = await import('../../services/api')
    const wrapper = mount(BookActions, {
      global: { stubs: { teleport: true } },
      props: { book: mockBook, currentUser: mockCurrentUser },
    })
    await wrapper.find('button[title="Zurückgeben"]').trigger('click')
    expect(fetchBookLoanDelete).toHaveBeenCalledWith(1)

  })
})
