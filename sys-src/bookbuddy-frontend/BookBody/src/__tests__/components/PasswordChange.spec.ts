import { describe, it, expect, vi } from 'vitest'
import { mount } from '@vue/test-utils'
import { updatePasswordApi } from '../../services/mockApi.ts'
import PasswordChange from '../../components/PasswordChange.vue'

vi.mock('@/services/mockApi', () => ({
  updatePasswordApi: vi.fn().mockResolvedValue({ success: true, message: 'Password updated' })
}))

describe('PasswordChange', () => {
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
    const wrapper = mount(PasswordChange, {
      global: { stubs: { teleport: true } }
    })
    await wrapper.find('#old-password').setValue('oldpass')
    await wrapper.find('#new-password').setValue('newpass')
    await wrapper.find('#confirm-password').setValue('newpass')
    await wrapper.find('form').trigger('submit.prevent')
    expect(updatePasswordApi).toHaveBeenCalledWith('oldpass', 'newpass')
  })
})
