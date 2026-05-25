import { createRouter, createWebHistory } from 'vue-router'
import HomeView from '@/views/HomeView.vue'
import BorrowedView from '@/views/BorrowedView.vue'
import OwnView from '@/views/OwnView.vue'
import ProfilView from '@/views/ProfilView.vue'

const routes = [
  { path: '/', component: HomeView },
  { path: '/borrowed', component: BorrowedView },
  { path: '/own', component: OwnView },
  { path: '/profil', component: ProfilView },
]

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: routes,
})

export default router
