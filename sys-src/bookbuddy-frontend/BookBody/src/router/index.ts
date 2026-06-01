import { createRouter, createWebHistory } from 'vue-router'
import HomeView from '@/views/HomeView.vue'

declare module 'vue-router' {
  interface RouteMeta {
    title?: string
  }
}

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    {
      path: '/',
      name: 'home',
      component: HomeView,
      meta: { title: 'Alle Bücher' },
    },
    {
      path: '/mine',
      name: 'mine',
      component: () => import('@/views/OwnView.vue'),
      meta: { title: 'Meine Bücher' },
    },
    {
      path: '/borrowed',
      name: 'borrowed',
      component: () => import('@/views/BorrowedView.vue'),
      meta: { title: 'Ausgeliehen' },
    },
  ],
})

export default router
