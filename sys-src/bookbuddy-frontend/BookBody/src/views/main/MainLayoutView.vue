<script setup lang="ts">
import { computed, onMounted } from 'vue'
import { RouterView, useRoute, useRouter } from 'vue-router'
import FilterBar from '@/components/FilterBar.vue'
import SearchOverlay from '@/components/SearchOverlay.vue'
import AddOverlay from '@/components/AddOverlay.vue'
import ProfilOverlay from '@/components/ProfilOverlay.vue'
import { activeOverlay, openOverlay, overlayBook } from '@/composables/useOverlay'
import { useUrlSync } from '@/composables/useUrlSync'
import { useLayoutOrchestrator } from '@/composables/useLayoutOrchestrator'
import { useUserStore } from '@/stores/user.ts'
import { useBookStore } from '@/stores/books.ts'
import { storeToRefs } from 'pinia'
import BookOverlay from '@/components/BookOverlay.vue'

const route = useRoute()
const router = useRouter()

//TODO: überlegen ob Refs an Unter-Views und Filter weitergegeben werden können
const userStore = useUserStore()
const bookStore = useBookStore()
const { users } = storeToRefs(userStore)
const { navGenres } = storeToRefs(bookStore)

//const { users, currentUser } = storeToRefs(userStore)
//const { navGenres, genresWithBooks } = storeToRefs(bookStore)

//TODO: schauen dass reactiv auf Änderungne von users und navGenres reagiert
const { toFilterQuery, showOwnerFilters } = useUrlSync(users)
//TODO: schauen dass reactiv auf Änderungne von users und navGenres reagiert
const {
  activeCategory,
  bookListOpen,
  isMobile,
  mobileBarVisible,
  ready,
  closeBookList,
  onCategoryClick,
} = useLayoutOrchestrator(navGenres, users)

// Navigation
const goTo = (path: string) => {
  router.push({
    path,
    query: toFilterQuery(),
  })
}

// User
const avatarInitial = computed(() => {
  const displayName = userStore.currentUser?.displayName || userStore.currentUser?.username
  return displayName ? displayName.charAt(0).toUpperCase() : ''
})

onMounted(() => {
  bookStore.loadBooks()
  userStore.loadUsers()
})
</script>

<template>
  <main :class="{ 'book-open': isMobile && bookListOpen }">
    <nav class="tabs">
      <button type="button" :class="{ active: route.path === '/' }" @click="goTo('/')">
        Alle Bücher
      </button>
      <button type="button" :class="{ active: route.path === '/mine' }" @click="goTo('/mine')">
        Meine Bücher
      </button>
      <button
        type="button"
        :class="{ active: route.path === '/borrowed' }"
        @click="goTo('/borrowed')"
      >
        Ausgeliehen
      </button>
    </nav>

    <div class="filters-wrap desktop-filters">
      <FilterBar :show-owner-filters="showOwnerFilters" />
    </div>

    <div class="mobile-controls" :class="{ visible: mobileBarVisible }">
      <button class="mobile-back" type="button" @click="closeBookList()">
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

    <div class="layout" :class="{ open: bookListOpen, 'no-anim': !ready }">
      <aside class="side">
        <nav>
          <a
            v-for="genre in bookStore.navGenres"
            :key="genre.id"
            :href="'#' + genre.id"
            :class="{ active: activeCategory === genre.id }"
            @click="onCategoryClick($event, genre.id)"
          >
            {{ genre.name }}
          </a>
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
              <svg viewBox="0 0 24 24">
                <path d="M12 5v14M5 12h14" />
              </svg>
            </span>

            <span>Hinzufügen</span>
          </button>

          <button type="button" @click="openOverlay('profil')">
            <span class="avatar">
              <svg viewBox="0 0 24 24">
                <circle cx="12" cy="12" r="10.25" />
                <text x="12" y="12">{{ avatarInitial }}</text>
              </svg>
            </span>

            <span>Profil</span>
          </button>
        </div>
      </aside>

      <div class="content">
        <RouterView />
      </div>
    </div>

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
  <BookOverlay
    v-if="activeOverlay === 'book'"
    :currentUser="userStore.currentUser"
    :book="overlayBook"
  />
</template>
