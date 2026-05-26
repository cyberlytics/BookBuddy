import { createRouter, createWebHistory } from 'vue-router'
import HomeView from '@/views/HomeView.vue'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    {
      path: '/',
      name: 'home',
      component: HomeView,
    },
    {
      path: '/mine',
      name: 'mine',
      component: () => import('@/views/OwnView.vue'),
    },
    {
      path: '/borrowed',
      name: 'borrowed',
      component: () => import('@/views/BorrowedView.vue'),
    },
    {
      path: '/profil',
      name: 'profil',
      component: () => import('@/views/ProfilView.vue'),
    },
  ],
})

export default router
