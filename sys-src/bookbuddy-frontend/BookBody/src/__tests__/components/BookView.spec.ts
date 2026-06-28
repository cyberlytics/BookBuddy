import { describe, it, expect, vi } from 'vitest'
import { createApp } from 'vue'
import { createPinia, setActivePinia } from 'pinia'
import { mount } from '@vue/test-utils'
import BookView from '../../components/BookView.vue'
import type { Book, User } from '../../types'

    describe('BookView', () => {
      const mockCurrentUser: User = { id: 1, username: 'testuser', displayName: 'Test User' }
      const mockFriendUser: User = { id: 2, username: 'friend user', displayName: 'Friend User' }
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

      it('contains action an detail section', async () => {
        const wrapper = mount(BookView, {
          global: { stubs: { teleport: true } },
          props: { book: mockBook, currentUser: mockCurrentUser },
        })
        expect(wrapper.text()).to.toContain('merken')
        expect(wrapper.text()).to.toContain('Lade Buchdetails')
      })

      it('can use edit button if own book', async () => {
        mockBook.owner = mockCurrentUser
        const wrapper = mount(BookView, {
          global: { stubs: { teleport: true } },
          props: { book: mockBook, currentUser: mockCurrentUser },
        })
        expect(wrapper.find('button[title="Bearbeiten"]').exists()).toBe(true)
        await wrapper.find('button[title="Bearbeiten"]').trigger('click')
        expect(wrapper.text()).to.toContain('Isbn')
      })

      it('has no edit button if foreign book', async () => {
        mockBook.owner = mockFriendUser
        const wrapper = mount(BookView, {
          global: { stubs: { teleport: true } },
          props: { book: mockBook, currentUser: mockCurrentUser },
        })
        expect(wrapper.find('button[title="Bearbeiten"]').exists()).toBe(false)
      })


    })
