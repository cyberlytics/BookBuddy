import { describe, it, expect, } from 'vitest'
import { mount } from '@vue/test-utils'
import DisplayName from '../../components/DisplayName.vue'
import { createApp } from 'vue'
import { createPinia, setActivePinia } from 'pinia'
import type { User } from '../../types'
import { useUserStore } from '../../stores/user'

describe('DisplayName', () => {
  const mockCurrentUser: User = { id:1, username: 'testuser', displayName: 'Test User' }
  const mockFriendUser: User = { id: 2, username: 'friend user', displayName: 'Friend User' }
  const app = createApp({})
  const pinia = createPinia()
  app.use(pinia)
  setActivePinia(pinia)
  const userStore = useUserStore()
  userStore.currentUser = mockCurrentUser

  it('renders displayname in view mode', () => {
    const wrapper = mount(DisplayName, {
      global: { stubs: { teleport: true } },
      props: { user: mockCurrentUser },
    })
    expect(wrapper.text()).toContain('Test User')
    expect(wrapper.text()).toContain('@testuser')
  })

  it('switches to edit mode when edit button clicked', async () => {
    const wrapper = mount(DisplayName, {
      global: { stubs: { teleport: true } },
      props: { user: mockCurrentUser },
    })
    await wrapper.find('button[title="Bearbeiten"]').trigger('click')
    expect(wrapper.find('input').exists()).toBe(true)
  })

  it('edit button disabled if not current user', async () => {
    const wrapper = mount(DisplayName, {
      global: { stubs: { teleport: true } },
      props: { user: mockFriendUser },
    })
    expect(wrapper.find('button[title="Bearbeiten"]').exists()).toBe(false)
  })

  it('shows error when saving empty displayname', async () => {
    const wrapper = mount(DisplayName, {
      global: { stubs: { teleport: true } },
      props: { user: mockCurrentUser },
    })
    await wrapper.find('button[title="Bearbeiten"]').trigger('click')
    await wrapper.find('input').setValue('')
    await wrapper.find('button[title="Speichern"]').trigger('click')
    expect(wrapper.text()).toContain('darf nicht leer sein')
  })
})

