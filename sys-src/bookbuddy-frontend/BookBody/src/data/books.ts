import type { Category } from '@/types'
import { ref } from 'vue'

const raw: [string, string, string[]][] = [
  ['unterhaltung', 'Unterhaltung', [
    "9780439708180|Harry Potter and the Philosopher's Stone|Lea",
    '9781847245458|The Girl with the Dragon Tattoo|Tim',
    "9780345391803|The Hitchhiker's Guide to the Galaxy|Karin",
    '9780307588364|Gone Girl|Tim',
    '9780756404741|The Name of the Wind|Lea',
    '9780439023481|The Hunger Games|Karin',
  ]],
  ['wissen', 'Wissen', [
    '9780062316097|Sapiens|Tim',
    '9780735211292|Atomic Habits|Karin',
    '9780374533557|Thinking, Fast and Slow|Lea',
    '9781524763138|Becoming|Lea',
    '9780399590504|Educated|Karin',
    '9780143127741|The Body Keeps the Score|Tim',
  ]],
  ['lernen', 'Lernen', [
    '9780132350884|Clean Code|Tim',
    '9780135957059|The Pragmatic Programmer|Lea',
    '9781455586691|Deep Work|Karin',
    '9780674729018|Make It Stick|Tim',
    '9780399165245|A Mind for Numbers|Lea',
  ]],
  ['kinder', 'Kinder', [
    '9780156012195|The Little Prince|Lea',
    '9780061124952|Charlotte\'s Web|Karin',
    '9780142410370|Matilda|Tim',
    '9780064431781|Where the Wild Things Are|Lea',
  ]],
  ['comics', 'Comics', [
    '9780375422300|Persepolis|Karin',
    '9780679748403|Maus|Tim',
    '9780930289232|Watchmen|Lea',
    '9781569319017|One Piece, Vol. 1|Karin',
  ]],
  ['freizeit', 'Freizeit', [
    '9781476753836|Salt, Fat, Acid, Heat|Karin',
    '9780743246262|The Joy of Cooking|Lea',
    '9780143130727|Ikigai|Tim',
    '9781607747307|The Life-Changing Magic of Tidying Up|Lea',
  ]],
  ['reise', 'Reise & Sprache', [
    '9780385486804|Into the Wild|Tim',
    '9780679731146|A Year in Provence|Karin',
    '9780143038412|Eat Pray Love|Lea',
  ]],
  ['sonstige', 'Sonstige', [
    '9781599869773|The Art of War|Tim',
    '9780140449334|Meditations|Karin',
    '9780807014271|Man\'s Search for Meaning|Lea',
  ]],
]

export const categories: Category[] = raw.map(([id, name, books]) => ({
  id,
  name,
  books: books.map(s => {
    const [isbn, title, owner] = s.split('|')
    return { isbn, title, owner }
  }),
}))

export const filterOptions = ['Karin', 'Tim', 'Lea', 'Tom'] as const

export const markedIsbns = ref<Set<string>>(new Set([
  '9780439708180',
  '9780062316097',
  '9780132350884',
  '9780375422300',
  '9780385486804',
]))

export const coverUrl = (isbn: string): string =>
  `https://covers.openlibrary.org/b/isbn/${isbn}-L.jpg`
