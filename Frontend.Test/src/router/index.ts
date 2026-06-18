import { createRouter, createWebHistory } from 'vue-router'
import HomeView from '../views/HomeView.vue'
import IT01PeopleView from '../views/IT01PeopleView.vue'
import IT02AuthView from '../views/IT02AuthView.vue'
import IT03ApprovalView from '../views/IT03ApprovalView.vue'
import IT04ProfileView from '../views/IT04ProfileView.vue'
import IT05QueueView from '../views/IT05QueueView.vue'
import IT06BarcodeView from '../views/IT06BarcodeView.vue'
import IT07QrView from '../views/IT07QrView.vue'
import IT08QuestionsView from '../views/IT08QuestionsView.vue'
import IT09CommentsView from '../views/IT09CommentsView.vue'
import IT10QuizView from '../views/IT10QuizView.vue'

export const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/', name: 'home', component: HomeView },
    { path: '/it01', name: 'it01', component: IT01PeopleView },
    { path: '/it02', name: 'it02', component: IT02AuthView },
    { path: '/it03', name: 'it03', component: IT03ApprovalView },
    { path: '/it04', name: 'it04', component: IT04ProfileView },
    { path: '/it05', name: 'it05', component: IT05QueueView },
    { path: '/it06', name: 'it06', component: IT06BarcodeView },
    { path: '/it07', name: 'it07', component: IT07QrView },
    { path: '/it08', name: 'it08', component: IT08QuestionsView },
    { path: '/it09', name: 'it09', component: IT09CommentsView },
    { path: '/it10', name: 'it10', component: IT10QuizView },
  ],
})
