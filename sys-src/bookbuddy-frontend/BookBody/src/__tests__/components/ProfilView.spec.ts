import { describe, it, expect, vi } from 'vitest'
import { mount } from '@vue/test-utils'
import ProfilOverlay from '../../components/ProfilOverlay.vue'

vi.mock('@/services/mockApi', () => ({
  getCurrentUserApi: vi.fn().mockResolvedValue({ name: 'testuser', displayname: 'Test User' }),
  updatePasswordApi: vi.fn().mockResolvedValue({ success: true, message: 'Updated' })
}))

vi.mock('@/data/user', () => ({
  logout: vi.fn(),
  deleteKonto: vi.fn()
}))

describe('ProfilOverlay', () => {
  it('renders profile sections', async () => {
    const wrapper = mount(ProfilOverlay, {
      global: { stubs: { teleport: true } },
    })
    await wrapper.vm.$nextTick()
    expect(wrapper.text()).toContain('Profil')
    expect(wrapper.text()).toContain('Freunde')
    expect(wrapper.text()).toContain('Konto')
  })

  it('shows loading state initially', () => {
    const wrapper = mount(ProfilOverlay, {
      global: { stubs: { teleport: true } },
    })
    expect(wrapper.text()).toContain('Lade Profildaten...')
  })

  it('toggles password change section', async () => {
    const wrapper = mount(ProfilOverlay, {
      global: { stubs: { teleport: true } },
    })
    await wrapper.setData({ showPasswordChange: false })
    await wrapper.vm.$nextTick()
    const btn = wrapper
      .findAll('button')
      .find((button) => button.text().trim().includes('Passwort'))
    await btn?.trigger('click')
    expect(wrapper.emitted()).toHaveProperty('click')
    expect(wrapper.html()).toContain('Aktuelles Passwort eingeben')
  })
})
