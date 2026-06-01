<script setup lang="ts">
import { computed, watchEffect } from 'vue'
import { useRoute, useRouter, RouterView } from 'vue-router'
import { categories } from '@/data/books'
import FilterBar from '@/components/FilterBar.vue'
import { activeOverlay, openOverlay } from '@/composables/useOverlay'
import SearchOverlay from '@/components/SearchOverlay.vue'
import AddOverlay from '@/components/AddOverlay.vue'
import ProfilOverlay from '@/components/ProfilOverlay.vue'
import { useUrlSync } from '@/composables/useUrlSync'
import { useLayoutOrchestrator } from '@/composables/useLayoutOrchestrator'
import { currentUser } from '@/composables/useCurrentUser'

const route = useRoute()
const router = useRouter()

// ─── Document title ──────────────────────────────────────────────────────────
watchEffect(() => {
  document.title = route.meta.title ? `${route.meta.title} | BookBuddy` : 'BookBuddy'
})

// ─── URL ↔ filter + overlay sync ─────────────────────────────────────────────
const { toFilterQuery } = useUrlSync()

// ─── Tabs ────────────────────────────────────────────────────────────────────
const tabs = [
  { label: 'Alle Bücher', to: '/' },
  { label: 'Meine Bücher', to: '/mine' },
  { label: 'Ausgeliehen', to: '/borrowed' },
]

// Navigate while preserving active filter params; overlay is intentionally dropped on tab change.
// Owner filters are excluded from the /mine query so fromFilterQuery clears them on arrival.
const goTo = (path: string) => {
  const query = toFilterQuery()
  if (path === '/mine') delete query.owners
  router.push({ path, query })
}

// ─── Mobile layout ────────────────────────────────────────────────────────────
const {
  activeCategory,
  layoutOpen,
  isMobile,
  mobileBarVisible,
  ready,
  closeBooks,
  onCategoryClick,
} = useLayoutOrchestrator()

// ─── Owner-filter visibility (Gemerkt pill always stays) ─────────────────────
const showOwnerFilters = computed(() => route.path !== '/mine')
</script>

<template>
  <main :class="{ 'book-open': isMobile && layoutOpen }">
    <!-- Tabs -->
    <nav class="tabs">
      <button
        v-for="t in tabs"
        :key="t.to"
        :class="{ active: route.path === t.to }"
        @click="goTo(t.to)"
      >
        {{ t.label }}
      </button>
    </nav>

    <!-- Desktop filters -->
    <div class="filters-wrap desktop-filters">
      <FilterBar :show-owner-filters="showOwnerFilters" />
    </div>

    <!-- Mobile top bar (back button + filters) -->
    <div class="mobile-controls" :class="{ visible: mobileBarVisible }">
      <button class="mobile-back" type="button" @click="closeBooks()">
        <svg viewBox="0 0 24 24">
          <path d="M15 18 9 12l6-6" />
          <path d="M10 12h11" />
        </svg>
        <span>Zurück</span>
      </button>
      <div class="filters-wrap mobile-filters">
        <FilterBar :show-owner-filters="showOwnerFilters" />
      </div>
    </div>

    <!-- Main layout -->
    <div class="layout" :class="{ open: layoutOpen, 'no-anim': !ready }">
      <!-- Sidebar: category nav + tools -->
      <aside class="side">
        <nav>
          <a
            v-for="g in categories"
            :key="g.id"
            :class="{ active: activeCategory === g.id }"
            :href="'#' + g.id"
            @click="onCategoryClick($event, g.id)"
            >{{ g.name }}</a
          >
        </nav>

        <div class="tools">
          <button type="button" @click="openOverlay('search')">
            <span class="ico">
              <svg viewBox="0 0 24 24">
                <circle cx="11" cy="11" r="7" />
                <path d="m16.5 16.5 4 4" />
              </svg>
            </span>
            <span>Suche</span>
          </button>
          <button type="button" @click="openOverlay('add')">
            <span class="ico">
              <svg viewBox="0 0 24 24"><path d="M12 5v14M5 12h14" /></svg>
            </span>
            <span>Hinzufügen</span>
          </button>
          <button type="button" @click="openOverlay('profil')">
            <span class="avatar">
              <svg viewBox="0 0 24 24">
                <circle cx="12" cy="12" r="10.25" />
                <text x="12" y="12">{{ currentUser.charAt(0) }}</text>
              </svg>
            </span>
            <span>Profil</span>
          </button>
        </div>
      </aside>

      <!-- Content: current route view -->
      <div class="content">
        <RouterView />
      </div>
    </div>

    <!-- Footer -->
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
  <AddOverlay v-if="activeOverlay === 'add'" />
  <ProfilOverlay v-if="activeOverlay === 'profil'" />
</template>
