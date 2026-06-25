import { describe, it, expect, vi } from 'vitest'
import { mount } from '@vue/test-utils'
import FriendsList from '../../components/FriendsList.vue'
import { createApp } from 'vue'
import { createPinia, setActivePinia } from 'pinia'
import { useUserStore } from '../..//stores/user'

vi.mock('@/services/api', () => ({
  fetchFriends: vi.fn().mockResolvedValue([]),
  fetchMe: vi.fn().mockResolvedValue({ id: 1, username: 'testuser', displayName: 'Test User' }),
  fetchFriendsAdd: vi.fn().mockResolvedValue({ success: true, message: 'Added' }),
  fetchFriendsIdDelete: vi.fn().mockImplementation((id :number) => {
    return Promise.resolve(undefined)
  }),
}))


describe('FriendsList', () => {
  const app = createApp({})
  const pinia = createPinia()
  app.use(pinia)
  setActivePinia(pinia)

  it('no friends error message', async () => {
    const wrapper = mount(FriendsList, {
      global: { stubs: { teleport: true } }
    })
    expect(wrapper.text()).toContain('Keine Freunde vorhanden')
  })

  it('shows error when adding empty friend name', async () => {
    const wrapper = mount(FriendsList, {
      global: { stubs: { teleport: true } }
    })
    await wrapper.find('form').trigger('submit.prevent')
    expect(wrapper.text()).toContain('Bitte Benutzernamen eingeben')
  })

 it('calls fetchFriendsAdd when form submitted with name', async () => {
   const { fetchFriendsAdd } = await import('../../services/api')
   const wrapper = mount(FriendsList, {
     global: { stubs: { teleport: true } },
   })
   await wrapper.find('#friend-name').setValue('newfriend')
   await wrapper.find('form').trigger('submit.prevent')
   expect(fetchFriendsAdd).toHaveBeenCalledWith('newfriend')
 })

  it('calls fetchFriendsIdDelete when delete friend', async () => {
    vi.stubGlobal('confirm', vi.fn().mockReturnValue(true))
    const { fetchFriendsIdDelete } = await import('../../services/api')
    const userStore = useUserStore()
    userStore.friends = [{ id: 2, username: 'friend user', displayName: 'Friend User' }]
    const wrapper = mount(FriendsList, {
      global: { stubs: { teleport: true } },
    })
    expect(wrapper.text()).not.toContain('Keine Freunde vorhanden')
    await wrapper.find('button[title="Löschen"]').trigger('click')
    globalThis.confirm()
    expect(fetchFriendsIdDelete).toHaveBeenCalledWith(2)
  })

  it('dont calls fetchFriendsIdDelete when delete friend rejectet', async () => {
    vi.stubGlobal('confirm', vi.fn().mockReturnValue(false))
    const { fetchFriendsIdDelete } = await import('../../services/api')
    const userStore = useUserStore()
    userStore.friends = [{ id: 2, username: 'friend user', displayName: 'Friend User' }]
    const wrapper = mount(FriendsList, {
      global: { stubs: { teleport: true } },
    })
    expect(wrapper.text()).not.toContain('Keine Freunde vorhanden')
    await wrapper.find('button[title="Löschen"]').trigger('click')
    globalThis.confirm()
    expect(fetchFriendsIdDelete).not.toHaveBeenCalled()
  })
})
