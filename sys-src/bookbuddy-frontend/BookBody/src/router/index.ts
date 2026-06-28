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
      meta: { requiresAuth: true },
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
      meta: { requiresAuth: false },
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
router.beforeEach((to, from) => {
  const token = localStorage.getItem('token');

  if (to.meta.requiresAuth && !token) {
    return '/login'
  } else if ((to.path === '/login' || to.path ==='/register') && token) {
    return '/'
  } else {
    return
  }
});

router.afterEach((to) => {
  document.title = to.meta.title ? `${to.meta.title} | BookBuddy` : 'BookBuddy'
})

export default router
