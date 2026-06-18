<template>
  <section class="page">
    <p class="eyebrow">IT05</p>
    <h1>Queue Ticket</h1>

    <div class="exam-frame">
      <div class="exam-title">{{ screenTitle }}</div>
      <div class="exam-body exam-centered">
        <template v-if="screen === 'home'">
          <button class="queue-home-button" @click="next">รับบัตรคิว</button>
          <button class="secondary" @click="reset">ล้างคิว</button>
        </template>

        <template v-else-if="screen === 'ticket'">
          <p>หมายเลขคิว</p>
          <strong class="queue-number">{{ viewCode }}</strong>
          <p class="muted-line">วันที่ : {{ issuedAt }}</p>
          <button @click="backHome">กลับไปหน้ารับบัตรคิว</button>
        </template>

        <template v-else>
          <button @click="reset">ล้างคิว</button>
          <p>หมายเลขคิวปัจจุบัน</p>
          <strong class="queue-number">{{ viewCode }}</strong>
          <button @click="backHome">กลับไปหน้ารับบัตรคิว</button>
        </template>

        <p class="error">{{ error }}</p>
      </div>
    </div>
  </section>
</template>

<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { api } from '../lib/api'

const screen = ref<'home' | 'ticket' | 'reset'>('home')
const viewCode = ref('00')
const issuedAt = ref('')
const error = ref('')

const screenTitle = computed(() => {
  if (screen.value === 'ticket') return 'IT 05-2'
  if (screen.value === 'reset') return 'IT 05-3'
  return 'IT 05-1'
})

async function load() {
  const result = await api<{ currentCode: string }>('/queue')
  viewCode.value = result.currentCode
}

async function next() {
  error.value = ''
  try {
    const result = await api<{ code: string }>('/queue/next', { method: 'POST', body: '{}' })
    viewCode.value = result.code
    issuedAt.value = new Date().toLocaleString('th-TH')
    screen.value = 'ticket'
  } catch (err) {
    error.value = err instanceof Error ? err.message : 'Cannot get ticket.'
  }
}

async function reset() {
  error.value = ''
  try {
    const result = await api<{ code: string }>('/queue/reset', { method: 'POST', body: '{}' })
    viewCode.value = result.code
    screen.value = 'reset'
  } catch (err) {
    error.value = err instanceof Error ? err.message : 'Cannot reset queue.'
  }
}

async function backHome() {
  await load()
  screen.value = 'home'
}

onMounted(load)
</script>
