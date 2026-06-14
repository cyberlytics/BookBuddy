import { createRouter, createWebHistory } from 'vue-router'

import MainLayoutView from '@/views/main/MainLayoutView.vue'
import AuthLayoutView from '@/views/auth/AuthLayoutView.vue'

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
      component: MainLayoutView,
      children: [
        {
          path: '',
          name: 'home',
          component: () => import('@/views/main/HomeView.vue'),
          meta: { title: 'Alle Bücher' },
        },
        {
          path: 'mine',
          name: 'mine',
          component: () => import('@/views/main/OwnView.vue'),
          meta: { title: 'Meine Bücher' },
        },
        {
          path: 'borrowed',
          name: 'borrowed',
          component: () => import('@/views/main/BorrowedView.vue'),
          meta: { title: 'Ausgeliehen' },
        },
      ],
    },
    {
      path: '/',
      component: AuthLayoutView,
      children: [
        {
          path: 'login',
          name: 'login',
          component: () => import('@/views/auth/LoginView.vue'),
          meta: { title: 'Anmelden' },
        },
        {
          path: 'register',
          name: 'register',
          component: () => import('@/views/auth/RegisterView.vue'),
          meta: { title: 'Registrieren' },
        },
      ],
    },
  ],
})

router.afterEach((to) => {
  document.title = to.meta.title ? `${to.meta.title} | BookBuddy` : 'BookBuddy'
})

export default router
