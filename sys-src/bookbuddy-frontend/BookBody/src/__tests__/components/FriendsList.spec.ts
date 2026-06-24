import { describe, it, expect, vi } from 'vitest'
import { mount } from '@vue/test-utils'
import FriendsList from '../../components/FriendsList.vue'

vi.mock('@/data/friends', () => ({
  getFriends: vi.fn().mockResolvedValue([]),
  addFriend: vi.fn().mockResolvedValue({ success: true, message: 'Added' }),
  deleteFriend: vi.fn().mockResolvedValue(undefined)
}))

describe('FriendsList', () => {
  it('load friends', async () => {
    const wrapper = mount(FriendsList, {
      global: { stubs: { teleport: true } }
    })
    expect(wrapper.text()).toContain('Lade Freunde')
  })

  it('shows error when adding empty friend name', async () => {
    const wrapper = mount(FriendsList, {
      global: { stubs: { teleport: true } }
    })
    await wrapper.find('form').trigger('submit.prevent')
    expect(wrapper.text()).toContain('Bitte Benutzernamen eingeben')
  })

  //TODO Test Mockapi
  // it('calls addFriend when form submitted with name', async () => {
  //   const { addFriend } = await import('../../components/friends.ts')
  //   const wrapper = mount(FriendsList, {
  //     global: { stubs: { teleport: true } }
  //   })
  //   await wrapper.find('#friend-name').setValue('newfriend')
  //   await wrapper.find('form').trigger('submit.prevent')
  //   expect(addFriend).toHaveBeenCalledWith('newfriend')
  // })
})
