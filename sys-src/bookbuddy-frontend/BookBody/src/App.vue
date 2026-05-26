<script setup lang="ts">
import { ref, computed, nextTick, watch, onMounted, onBeforeUnmount } from 'vue'
import { useRoute, useRouter, RouterView } from 'vue-router'
import { genres } from '@/data/books'
import { selectedFilterOptions } from '@/composables/useSharedState'
import FilterBar from '@/components/FilterBar.vue'
import { activeOverlay, openOverlay } from '@/composables/useOverlay'
import SearchOverlay from '@/components/SearchOverlay.vue'
import ProfilOverlay from '@/components/ProfilOverlay.vue'

const route = useRoute()
const router = useRouter()

const tabs = [
  { label: 'Alle Bücher', to: '/' },
  { label: 'Meine Bücher', to: '/mine' },
  { label: 'Ausgeliehen', to: '/borrowed' },
]

// Hide person-filter pills on /mine
const showFilters = computed(() => route.path !== '/mine')

// ─── Layout state ────────────────────────────────────────────────────────────

const activeGenre      = ref(genres[0].id)
const layoutOpen       = ref(false)
const isMobile         = ref(false)
const mobileBarVisible = ref(true)
const ready            = ref(false)
const mobileBarHeight  = ref(0)

// ─── Helpers ─────────────────────────────────────────────────────────────────

const getMobileContentGap = (): number => {
  const raw = getComputedStyle(document.documentElement).getPropertyValue('--mobile-content-gap')
  return parseFloat(raw) || 0
}

const measureMobileBarHeight = (): number => {
  if (!isMobile.value || !layoutOpen.value) return 0
  const el = document.querySelector('.mobile-controls')
  return el ? Math.ceil((el as HTMLElement).getBoundingClientRect().height) : 0
}

const updateMobileBarHeight = (): void => {
  nextTick(() => {
    requestAnimationFrame(() => {
      const h = measureMobileBarHeight()
      mobileBarHeight.value = h
      document.documentElement.style.setProperty('--mobile-bar-h', h + 'px')
    })
  })
}

const getMobileBarHeight = (): number => {
  if (!isMobile.value || !layoutOpen.value) return 0
  return mobileBarHeight.value || measureMobileBarHeight()
}

// ─── Mobile bar show/hide on scroll ──────────────────────────────────────────

let lastScrollY   = 0
let forceBarUntil = 0
let ticking       = false

const showMobileBar = (duration = 0): void => {
  mobileBarVisible.value = true
  if (duration) forceBarUntil = Date.now() + duration
}

const updateMobileBar = (): void => {
  ticking = false
  if (!isMobile.value || !layoutOpen.value) {
    lastScrollY = window.scrollY
    return
  }
  const y     = window.scrollY
  const delta = y - lastScrollY
  const forced = Date.now() < forceBarUntil

  if (delta > 10 && y > getMobileBarHeight() + 18) {
    mobileBarVisible.value = false
    forceBarUntil = 0
  } else if (y <= 4 || forced) {
    mobileBarVisible.value = true
  } else if (delta < -2) {
    mobileBarVisible.value = true
  }
  lastScrollY = y
}

const onScrollForBar = (): void => {
  if (ticking) return
  ticking = true
  requestAnimationFrame(updateMobileBar)
}

// ─── Active genre detection ───────────────────────────────────────────────────

const setActive = (): void => {
  if (isMobile.value && !layoutOpen.value) return
  const sections = [...document.querySelectorAll('.section')]
  if (!sections.length) {
    if (selectedFilterOptions.value.length) activeGenre.value = ''
    return
  }

  let current = sections[0].id
  const probeY = window.scrollY + (isMobile.value
    ? getMobileBarHeight() + 90
    : window.innerHeight * 0.34)

  sections.forEach(s => {
    if ((s as HTMLElement).offsetTop <= probeY) current = s.id
  })
  activeGenre.value = current
}

// ─── Genre navigation ─────────────────────────────────────────────────────────

const scrollToGenre = (id: string, behavior: ScrollBehavior = 'smooth'): void => {
  const el = document.getElementById(id)
  if (!el) return
  const offset = isMobile.value ? getMobileBarHeight() + getMobileContentGap() : 0
  const target = Math.max(0, el.getBoundingClientRect().top + window.scrollY - offset)
  window.scrollTo({ top: target, behavior })
}

const openBooks = (id: string, behavior: ScrollBehavior = 'smooth'): void => {
  const wasOpen = layoutOpen.value
  activeGenre.value = id
  layoutOpen.value  = true
  showMobileBar(900)

  nextTick(() => {
    updateMobileBarHeight()
    const delay = wasOpen ? 30 : 70

    window.setTimeout(() => {
      updateMobileBarHeight()
      showMobileBar(900)
      scrollToGenre(id, behavior)
      lastScrollY = window.scrollY

      window.setTimeout(() => {
        showMobileBar(350)
        updateMobileBarHeight()
        setActive()
        lastScrollY = window.scrollY
      }, behavior === 'smooth' ? 520 : 50)
    }, delay)
  })
}

const closeBooks = (push = true): void => {
  layoutOpen.value       = false
  mobileBarVisible.value = true
  forceBarUntil          = 0
  mobileBarHeight.value  = 0
  document.documentElement.style.setProperty('--mobile-bar-h', '0px')

  if (push) history.pushState(null, '', location.pathname + location.search)

  nextTick(() => {
    window.scrollTo({ top: 0, behavior: 'smooth' })
  })
}

const onGenreClick = (e: Event, id: string): void => {
  if (!isMobile.value) {
    window.setTimeout(setActive, 350)
    return
  }
  e.preventDefault()
  if (location.hash !== '#' + id) history.pushState(null, '', '#' + id)
  openBooks(id)
}

// ─── Hash routing (for mobile back/forward) ────────────────────────────────

const handleRoute = (): void => {
  if (!isMobile.value) {
    setActive()
    return
  }
  const hash = location.hash.slice(1)
  if (genres.some(g => g.id === hash)) {
    openBooks(hash, 'auto')
  } else {
    layoutOpen.value       = false
    mobileBarVisible.value = true
    forceBarUntil          = 0
    mobileBarHeight.value  = 0
    document.documentElement.style.setProperty('--mobile-bar-h', '0px')
  }
}

// ─── Scroll + resize ──────────────────────────────────────────────────────────

const onScroll = (): void => {
  setActive()
  onScrollForBar()
}

let mql: MediaQueryList
let mobileBarObserver: ResizeObserver | null = null

const onResize = (): void => {
  const nextIsMobile = mql.matches
  const changed      = nextIsMobile !== isMobile.value
  isMobile.value     = nextIsMobile

  updateMobileBarHeight()

  if (changed) {
    if (!isMobile.value) {
      layoutOpen.value       = false
      mobileBarVisible.value = true
      forceBarUntil          = 0
      mobileBarHeight.value  = 0
      document.documentElement.style.setProperty('--mobile-bar-h', '0px')
    } else {
      handleRoute()
    }
  }
  setActive()
}

const observeMobileBar = (): void => {
  mobileBarObserver?.disconnect()
  mobileBarObserver = null
  const el = document.querySelector('.mobile-controls')
  if (!el || typeof ResizeObserver === 'undefined') return
  mobileBarObserver = new ResizeObserver(updateMobileBarHeight)
  mobileBarObserver.observe(el)
}

// ─── Watchers ────────────────────────────────────────────────────────────────

watch(selectedFilterOptions, () => nextTick(() => { updateMobileBarHeight(); setActive() }), { deep: true })
watch([layoutOpen, mobileBarVisible, isMobile], updateMobileBarHeight)
// Remeasure after the filter-bar collapse animation (0.22s) finishes
watch(() => route.path, () => { window.setTimeout(updateMobileBarHeight, 260) })

// ─── Lifecycle ───────────────────────────────────────────────────────────────

onMounted(() => {
  mql           = window.matchMedia('(max-width:799px)')
  isMobile.value = mql.matches
  lastScrollY    = window.scrollY

  window.addEventListener('scroll',   onScroll,     { passive: true })
  window.addEventListener('resize',   onResize)
  window.addEventListener('popstate', handleRoute)

  handleRoute()

  nextTick(() => {
    observeMobileBar()
    updateMobileBarHeight()
  })

  if (!isMobile.value && location.hash) {
    nextTick(() => document.querySelector(location.hash)?.scrollIntoView())
  }

  requestAnimationFrame(() => {
    requestAnimationFrame(() => {
      ready.value = true
      updateMobileBarHeight()
    })
  })
})

onBeforeUnmount(() => {
  window.removeEventListener('scroll',   onScroll)
  window.removeEventListener('resize',   onResize)
  window.removeEventListener('popstate', handleRoute)
  mobileBarObserver?.disconnect()
})
</script>

<template>
  <main :class="{ 'book-open': isMobile && layoutOpen }">

    <!-- ── Tabs ── -->
    <nav class="tabs">
      <button
        v-for="t in tabs"
        :key="t.to"
        :class="{ active: route.path === t.to }"
        @click="router.push(t.to)"
      >{{ t.label }}</button>
    </nav>

    <!-- ── Desktop filters ── -->
    <div class="filters-wrap desktop-filters">
      <FilterBar :show-filters="showFilters" />
    </div>

    <!-- ── Mobile top bar (back + filters) ── -->
    <div class="mobile-controls" :class="{ visible: mobileBarVisible }">
      <button
        class="mobile-back"
        type="button"
        aria-label="Zurück zu Genres"
        @click="closeBooks()"
      >
        <svg viewBox="0 0 24 24">
          <path d="M15 18 9 12l6-6"/>
          <path d="M10 12h11"/>
        </svg>
        <span>Zurück</span>
      </button>

      <div class="filters-wrap mobile-filters">
        <FilterBar :show-filters="showFilters" />
      </div>
    </div>

    <!-- ── Main layout ── -->
    <div class="layout" :class="{ open: layoutOpen, 'no-anim': !ready }">

      <!-- Sidebar -->
      <aside class="side">
        <nav>
          <a
            v-for="g in genres"
            :key="g.id"
            class="genre-link"
            :class="{ active: activeGenre === g.id }"
            :href="'#' + g.id"
            @click="onGenreClick($event, g.id)"
          >{{ g.name }}</a>
        </nav>

        <div class="tools">
          <button type="button" @click="openOverlay('search')">
            <span class="ico">
              <svg viewBox="0 0 24 24">
                <circle cx="11" cy="11" r="7"/>
                <path d="m16.5 16.5 4 4"/>
              </svg>
            </span>
            <span>Suche</span>
          </button>

          <button type="button">
            <span class="ico">
              <svg viewBox="0 0 24 24">
                <path d="M12 20s-7-4.4-9.2-9A5.2 5.2 0 0 1 12 5a5.2 5.2 0 0 1 9.2 6c-2.2 4.6-9.2 9-9.2 9Z"/>
              </svg>
            </span>
            <span>Favoriten</span>
          </button>

          <button type="button" @click="openOverlay('profil')">
            <span class="avatar">
              <svg viewBox="0 0 24 24">
                <circle cx="12" cy="12" r="10.25"/>
                <text x="12" y="12">M</text>
              </svg>
            </span>
            <span>Profil</span>
          </button>
        </div>
      </aside>

      <!-- Content (RouterView renders the current view here) -->
      <div class="content">
        <RouterView />
      </div>
    </div>

    <!-- ── Footer ── -->
    <footer class="footer">
      <small>© 2026 BookBuddy</small>
      <nav>
        <a href="#">Impressum</a>
        <a href="#">Datenschutz</a>
        <a href="#">AGB</a>
        <span class="pair">
          <a href="#">Kontakt</a>
          <a href="#">GitHub</a>
        </span>
      </nav>
    </footer>

  </main>
  <SearchOverlay v-if="activeOverlay === 'search'" />
  <ProfilOverlay v-if="activeOverlay === 'profil'" />
</template>