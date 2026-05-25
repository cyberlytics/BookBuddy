import { ref } from 'vue'

export const selectedFilterOptions = ref<string[]>([])

export function toggleFilterOption(option: string): void {
  const i = selectedFilterOptions.value.indexOf(option)
  if (i === -1) selectedFilterOptions.value.push(option)
  else selectedFilterOptions.value.splice(i, 1)
}

export function clearFilters(): void {
  selectedFilterOptions.value = []
}
