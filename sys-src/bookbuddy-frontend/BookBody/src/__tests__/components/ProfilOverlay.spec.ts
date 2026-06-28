import { describe, it, expect, vi } from 'vitest'
import { mount } from '@vue/test-utils'
import ProfilOverlay from '../../components/ProfilOverlay.vue'
import { createApp } from 'vue'
import { createPinia, setActivePinia } from 'pinia'

vi.mock('@/services/api', () => ({
  fetchMe: vi.fn().mockResolvedValue({ id: 1, username: 'testuser', displayName: 'Test User' }),
  fetchFriends: vi.fn().mockResolvedValue([]),
  fetchMeDelete: vi.fn().mockResolvedValue([]),
  fetchAuthLogout: vi.fn().mockResolvedValue([]),
}))

describe('ProfilOverlay', () => {
  const app = createApp({})
  const pinia = createPinia()
  app.use(pinia)
  setActivePinia(pinia)

  it('renders profile sections', async () => {
    const wrapper = mount(ProfilOverlay, {
      global: { stubs: { teleport: true } },
    })
    await wrapper.vm.$nextTick()
    expect(wrapper.text()).toContain('Profil')
    expect(wrapper.text()).toContain('Freunde')
    expect(wrapper.text()).toContain('Konto')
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

  it('calls fetchMeDelete', async () => {
    vi.stubGlobal('confirm', vi.fn().mockReturnValue(true))
    const { fetchMeDelete } = await import('../../services/api')
    const wrapper = mount(ProfilOverlay, {
      global: { stubs: { teleport: true } },
    })
    await wrapper.find('button[title="Löschen"]').trigger('click')
    globalThis.confirm()
    expect(fetchMeDelete).toHaveBeenCalledWith()
  })

  it('calls fetchAuthLogout', async () => {
    vi.stubGlobal('confirm', vi.fn().mockReturnValue(true))
    const { fetchAuthLogout } = await import('../../services/api')
    const wrapper = mount(ProfilOverlay, {
      global: { stubs: { teleport: true } },
    })
    await wrapper.find('button[title="Abmelden"]').trigger('click')
    globalThis.confirm()
    expect(fetchAuthLogout).toHaveBeenCalledWith()
  })
})
