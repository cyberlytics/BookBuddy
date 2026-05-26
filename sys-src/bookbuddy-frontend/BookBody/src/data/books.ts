import type { Genre } from '@/types'
import { ref } from 'vue'

const raw: [string, string, string[]][] = [
  ['roman', 'Roman', [
    '9780060837020|The Bell Jar|Lea',
    '9780441172719|Dune|Karin',
    '9780451524935|1984|Lea',
    '9780141439518|Pride and Prejudice|Karin',
    '9780307387899|The Road|Tim',
    '9780156628709|Mrs Dalloway|Lea',
  ]],
  ['design', 'Design', [
    '9780465050659|The Design of Everyday Things|Tim',
    "9780321965516|Don't Make Me Think, Revisited|Lea",
    '9780761169253|Steal Like an Artist|Karin',
    '9781501121746|Sprint|Tim',
    '9780385349369|Creative Confidence|Lea',
    '9781568989693|Thinking with Type|Karin',
  ]],
  ['sachbuch', 'Sachbuch', [
    '9780735211292|Atomic Habits|Karin',
    '9780374533557|Thinking, Fast and Slow|Lea',
    '9780062316097|Sapiens|Tim',
    '9780143127741|The Body Keeps the Score|Karin',
    '9780553380163|A Brief History of Time|Lea',
  ]],
  ['klassiker', 'Klassiker', [
    '9780743273565|The Great Gatsby|Tim',
    '9780061120084|To Kill a Mockingbird|Lea',
    '9780316769488|The Catcher in the Rye|Karin',
    '9780142437247|Moby-Dick|Tim',
  ]],
  ['biografie', 'Biografie', [
    '9781451648539|Steve Jobs|Karin',
    '9781524763138|Becoming|Lea',
    '9781501135927|Shoe Dog|Tim',
    '9780060936228|Just Kids|Lea',
  ]],
  ['poesie', 'Poesie', [
    '9780060931728|Ariel|Karin',
    '9780140421996|Leaves of Grass|Tim',
    '9780062509598|The Essential Rumi|Lea',
    '9780374528379|The Wild Iris|Karin',
  ]],
  ['kunst', 'Kunst', [
    '9780714832470|The Story of Art|Lea',
    '9780141035796|Ways of Seeing|Tim',
    '9780593652886|The Creative Act: A Way of Being|Karin',
  ]],
  ['sonstige', 'Sonstige', [
    '9781476753836|Salt, Fat, Acid, Heat|Karin',
    '9780375725340|The Art of Travel|Lea',
    '9780385486804|Into the Wild|Tim',
  ]],
]

export const genres: Genre[] = raw.map(([id, name, books]) => ({
  id,
  name,
  books: books.map(s => {
    const [isbn, title, owner] = s.split('|')
    return { isbn, title, owner }
  }),
}))

export const filterOptions = ['Karin', 'Tim', 'Lea', 'Tom'] as const

export const markedIsbns = ref<Set<string>>(new Set([
  '9780451524935',
  '9780062316097',
  '9780465050659',
  '9780743273565',
  '9781451648539',
]))

export const coverUrl = (isbn: string): string =>
  `https://covers.openlibrary.org/b/isbn/${isbn}-L.jpg`
