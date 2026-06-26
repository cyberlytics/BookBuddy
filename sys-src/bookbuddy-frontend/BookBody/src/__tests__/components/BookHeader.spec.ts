import { describe, expect, it, vi } from 'vitest'
import { createApp } from 'vue'
import { createPinia, setActivePinia } from 'pinia'
import { mount } from '@vue/test-utils'
import BookHeader from '../../components/BookHeader.vue'
import type { Book, User } from '../../types'
import type { CreateBookRequest, UpdateBookRequest } from '../../generated-api'

vi.mock('@/services/api', () => ({
  fetchBookPost: vi.fn().mockImplementation((book: CreateBookRequest) => {
    return Promise.resolve(undefined)
  }),
  fetchGenres: vi.fn().mockResolvedValue([]),
  fetchBooks: vi.fn().mockResolvedValue([]),
  fetchBookIdPatch: vi.fn().mockImplementation((id: number, book: UpdateBookRequest) => {
    return Promise.resolve(undefined)
  }),
}))

describe('BookHeader', () => {
  const mockCurrentUser: User = { id: 1, username: 'testuser', displayName: 'Test User' }
  const mockBook: Book = {
    id: 1,
    owner: mockCurrentUser,
    title: 'TestTitle',
    author: 'TestAuthor',
    isbn: 'TestIsbn',
    description: 'TestDescription',
    genreId: 0,
    cover: 'TestCover',
    loanTo: null,
    isMarked: false,
  }
  const app = createApp({})
  const pinia = createPinia()
  app.use(pinia)
  setActivePinia(pinia)

  it('create new book', async () => {
    const { fetchBookPost } = await import('../../services/api')
    const wrapper = mount(BookHeader, {
      global: { stubs: { teleport: true } },
      props: { book: null },
    })
    await wrapper.find('#title').setValue('NewBook')
    await wrapper.find('#isbn').setValue('NewIsbn')
    await wrapper.find('form').trigger('submit.prevent')
    expect(fetchBookPost).toHaveBeenCalledWith({title:"NewBook",isbn:"NewIsbn",author: "",
      cover: "https://covers.openlibrary.org/b/isbn/NewIsbn-L.jpg",
      description: null, genreId: undefined, isMarked: false,
    })
  })

  it('create book without isbn', async () => {
    const { fetchBookPost } = await import('../../services/api')
    const wrapper = mount(BookHeader, {
      global: { stubs: { teleport: true } },
      props: { book: null },
    })
    await wrapper.find('#title').setValue('NewBook')
    await wrapper.find('form').trigger('submit.prevent')
    expect(fetchBookPost).toHaveBeenCalledWith({
      title: 'NewBook',
      isbn: null,
      author: '',
      cover: '',
      description: null,
      genreId: undefined,
      isMarked: false,
    })
  })

  it('cant create book without isbn and title', async () => {
    const wrapper = mount(BookHeader, {
      global: { stubs: { teleport: true } },
      props: { book: null },
    })
    await wrapper.find('form').trigger('submit.prevent')
    expect(wrapper.text()).toContain('Bitte Title oder Isbn angeben')
  })

  it('change book', async () => {
    const { fetchBookIdPatch } = await import('../../services/api')
    const wrapper = mount(BookHeader, {
      global: { stubs: { teleport: true } },
      props: { book: mockBook },
    })
    await wrapper.find('#title').setValue('ChangedName')
    await wrapper.find('#description').setValue('NewDescription')
    await wrapper.find('form').trigger('submit.prevent')
    expect(fetchBookIdPatch).toHaveBeenCalledWith(1, {
      title: 'ChangedName',
      description: 'NewDescription',
    })
  })

  it('cant change book title and isbn to null', async () => {
    const wrapper = mount(BookHeader, {
      global: { stubs: { teleport: true } },
      props: { book: mockBook },
    })
    await wrapper.find('#title').setValue('')
    await wrapper.find('#isbn').setValue('')
    await wrapper.find('form').trigger('submit.prevent')
    expect(wrapper.text()).toContain('Bitte Title oder Isbn angeben')
  })
})
