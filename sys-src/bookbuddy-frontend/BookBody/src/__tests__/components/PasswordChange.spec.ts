import { describe, it, expect, vi } from 'vitest'
import { mount } from '@vue/test-utils'
import PasswordChange from '../../components/PasswordChange.vue'
import { createApp } from 'vue'
import { createPinia, setActivePinia } from 'pinia'

vi.mock('@/services/api', () => ({
  fetchMePatch: vi
    .fn()
    .mockResolvedValue((password?: string | null, displayName?: string | null) => {
      return Promise.resolve(undefined)
    }),
}))

describe('PasswordChange', () => {
  const app = createApp({})
  const pinia = createPinia()
  app.use(pinia)
  setActivePinia(pinia)

  it('shows error when fields are empty', async () => {
    const wrapper = mount(PasswordChange, {
      global: { stubs: { teleport: true } }
    })
    await wrapper.find('form').trigger('submit.prevent')
    expect(wrapper.text()).toContain('Bitte alle Felder ausfüllen')
  })

  it('shows error when passwords do not match', async () => {
    const wrapper = mount(PasswordChange, {
      global: { stubs: { teleport: true } }
    })
    await wrapper.find('#old-password').setValue('oldpass')
    await wrapper.find('#new-password').setValue('newpass')
    await wrapper.find('#confirm-password').setValue('different')
    await wrapper.find('form').trigger('submit.prevent')
    expect(wrapper.text()).toContain('stimmen nicht überein')
  })


   it('calls updatePasswordApi when valid', async () => {
     const { fetchMePatch } = await import('../../services/api')
     const wrapper = mount(PasswordChange, {
       global: { stubs: { teleport: true } }
     })
     await wrapper.find('#old-password').setValue('oldpass')
     await wrapper.find('#new-password').setValue('newpass')
     await wrapper.find('#confirm-password').setValue('newpass')
     await wrapper.find('form').trigger('submit.prevent')
     expect(fetchMePatch).toHaveBeenCalledWith('newpass')
   })
})
