import { describe, expect, it, vi } from 'vitest'
import { createApp } from 'vue'
import { createPinia, setActivePinia } from 'pinia'
import { mount } from '@vue/test-utils'
import BookDetails from '../../components/BookDetails.vue'

vi.mock('@/services/api', () => ({
  fetchBookDetails: vi.fn().mockImplementation((isbn: string) => {
    switch (isbn) {
      case 'wrong':
        return Promise.resolve(undefined)
      case 'right':
        return Promise.resolve({data:{subtitle: "Subtitle"}})
    }
}),
}))

describe('BookDetails', () => {
  const app = createApp({})
  const pinia = createPinia()
  app.use(pinia)
  setActivePinia(pinia)

  it('loading book details', async () => {
    const wrapper = mount(BookDetails, {
      global: { stubs: { teleport: true } },
      props: { isbn: 'wrong', bookDescription: '' },
    })
    expect(wrapper.text()).toContain('Lade Buchdetails ...')
  })

  it('no book details', async () => {
    const wrapper = mount(BookDetails, {
      global: { stubs: { teleport: true } },
      props: { isbn: 'wrong', bookDescription: '' },
    })
    await wrapper.vm.$nextTick()
    await wrapper.vm.$nextTick()
    await wrapper.vm.$nextTick()
    await wrapper.vm.$nextTick()
    expect(wrapper.text()).toContain('Keine Buchdetails ladbar')
  })

  it(' book details', async () => {
    const wrapper = mount(BookDetails, {
      global: { stubs: { teleport: true } },
      props: { isbn: 'right', bookDescription: '' },
    })
    await wrapper.vm.$nextTick()
    await wrapper.vm.$nextTick()
    await wrapper.vm.$nextTick()
    await wrapper.vm.$nextTick()
    expect(wrapper.text()).toContain('Subtitle')
  })
})
