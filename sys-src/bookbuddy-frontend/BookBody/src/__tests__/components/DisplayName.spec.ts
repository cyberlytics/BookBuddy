import { describe, it, expect, vi } from 'vitest'
import { mount } from '@vue/test-utils'
import DisplayName from '../../components/DisplayName.vue'

describe('DisplayName', () => {
  const mockUser = { name: 'testuser', displayname: 'Test User' }

  it('renders displayname in view mode', () => {
    const wrapper = mount(DisplayName, {
      global: { stubs: { teleport: true } },
      props: { modelValue: { ...mockUser } }
    })
    expect(wrapper.text()).toContain('Test User')
    expect(wrapper.text()).toContain('@testuser')
  })

  it('switches to edit mode when edit button clicked', async () => {
    const wrapper = mount(DisplayName, {
      global: { stubs: { teleport: true } },
      props: { modelValue: { ...mockUser } }
    })
    await wrapper.find('button[title="Bearbeiten"]').trigger('click')
    expect(wrapper.find('input').exists()).toBe(true)
  })

  it('shows error when saving empty displayname', async () => {
    const wrapper = mount(DisplayName, {
      global: { stubs: { teleport: true } },
      props: { modelValue: { ...mockUser } }
    })
    await wrapper.find('button[title="Bearbeiten"]').trigger('click')
    await wrapper.find('input').setValue('')
    await wrapper.find('button[title="Speichern"]').trigger('click')
    expect(wrapper.text()).toContain('darf nicht leer sein')
  })
})
