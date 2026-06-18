<template>
  <section class="page">
    <p class="eyebrow">IT02</p>
    <h1>Register and Login</h1>

    <div v-if="!userName" class="exam-frame">
      <div class="exam-title">IT 02-1</div>
      <div class="exam-body exam-centered">
        <form class="exam-form" @submit.prevent="login">
          <div class="exam-form-row">
            <label>User</label>
            <input v-model="loginForm.userName" required />
          </div>
          <div class="exam-form-row">
            <label>Password</label>
            <input v-model="loginForm.password" type="password" required />
          </div>
          <div class="exam-actions">
            <button>ลงชื่อเข้าใช้งาน</button>
          </div>
          <p class="form-link">
            <a href="#" @click.prevent="openRegister">สมัครสมาชิก</a>
          </p>
        </form>
      </div>
    </div>

    <div v-else class="exam-frame">
      <div class="exam-title">IT 02-3</div>
      <div class="exam-body exam-centered">
        <div class="exam-form">
          <div class="exam-form-row">
            <label>ผู้ใช้งาน</label>
            <input :value="userName" readonly />
          </div>
          <p class="notice">JWT token validated.</p>
          <div class="exam-actions">
            <button class="secondary" @click="logout">Logout</button>
          </div>
        </div>
      </div>
    </div>

    <dialog :open="showRegister">
      <form class="modal" @submit.prevent="register">
        <h2>IT 02-2</h2>
        <label>User <input v-model="registerForm.userName" required /></label>
        <label>Password <input v-model="registerForm.password" type="password" required /></label>
        <label>Confirm Password <input v-model="registerForm.confirmPassword" type="password" required /></label>
        <div class="actions">
          <button>สมัครสมาชิก</button>
          <button class="secondary" type="button" @click="closeRegister">Cancel</button>
        </div>
      </form>
    </dialog>

    <p class="notice">{{ message }}</p>
  </section>
</template>

<script setup lang="ts">
import { onMounted, reactive, ref } from 'vue'
import { api } from '../lib/api'

const message = ref('')
const userName = ref('')
const showRegister = ref(false)
const registerForm = reactive({ userName: '', password: '', confirmPassword: '' })
const loginForm = reactive({ userName: '', password: '' })

function openRegister() {
  message.value = ''
  showRegister.value = true
}

function closeRegister() {
  showRegister.value = false
  Object.assign(registerForm, { userName: '', password: '', confirmPassword: '' })
}

async function register() {
  message.value = ''
  if (registerForm.password !== registerForm.confirmPassword) {
    message.value = 'Password and Confirm Password ต้องเหมือนกัน'
    return
  }

  try {
    await api('/auth/register', { method: 'POST', body: JSON.stringify(registerForm) })
    Object.assign(registerForm, { userName: '', password: '', confirmPassword: '' })
    showRegister.value = false
    message.value = 'สมัครสมาชิกสำเร็จ'
  } catch (err) {
    message.value = err instanceof Error ? err.message : 'Register failed.'
  }
}

async function login() {
  message.value = ''
  try {
    const result = await api<{ token: string; userName: string }>('/auth/login', {
      method: 'POST',
      body: JSON.stringify(loginForm),
    })
    localStorage.setItem('token', result.token)
    userName.value = result.userName
    message.value = ''
  } catch (err) {
    message.value = err instanceof Error ? err.message : 'Login failed.'
  }
}

async function loadMe() {
  if (!localStorage.getItem('token')) return
  try {
    const me = await api<{ userName: string }>('/auth/me')
    userName.value = me.userName
  } catch {
    localStorage.removeItem('token')
  }
}

function logout() {
  localStorage.removeItem('token')
  userName.value = ''
}

onMounted(loadMe)
</script>
