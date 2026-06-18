<template>
  <section class="page">
    <p class="eyebrow">IT08</p>
    <h1>Question Management</h1>

    <div class="exam-frame">
      <div class="exam-title">{{ adding ? 'IT 08-2' : 'IT 08-1' }}</div>
      <div class="exam-body">
        <template v-if="!adding">
          <button @click="adding = true">เพิ่มข้อสอบ</button>

          <article v-for="question in questions" :key="question.id" class="question">
            <div class="page-head">
              <h2>{{ question.number }}. {{ question.text }}</h2>
              <button class="danger" @click="remove(question.id)">ลบ</button>
            </div>
            <label v-for="choice in parseChoices(question)" :key="choice.key" class="radio-line">
              <input type="radio" disabled />
              {{ choice.text }}
            </label>
          </article>
        </template>

        <form v-else class="exam-form" @submit.prevent="save">
          <div class="exam-form-row">
            <label>คำถาม</label>
            <input v-model="text" required />
          </div>
          <div v-for="choice in choices" :key="choice.key" class="exam-form-row">
            <label>คำตอบ {{ choice.key }}</label>
            <input v-model="choice.text" required />
          </div>
          <div class="exam-form-row">
            <label>คำตอบที่ถูก</label>
            <select v-model="correctChoiceKey">
              <option v-for="choice in choices" :key="choice.key">{{ choice.key }}</option>
            </select>
          </div>
          <p class="error">{{ error }}</p>
          <div class="exam-actions">
            <button>บันทึก</button>
            <button type="button" class="danger" @click="cancel">ยกเลิก</button>
          </div>
        </form>
      </div>
    </div>
  </section>
</template>

<script setup lang="ts">
import { onMounted, reactive, ref } from 'vue'
import { api, parseChoices, type Question } from '../lib/api'

const questions = ref<Question[]>([])
const adding = ref(false)
const text = ref('')
const correctChoiceKey = ref('A')
const error = ref('')
const choices = reactive([
  { key: 'A', text: '' },
  { key: 'B', text: '' },
  { key: 'C', text: '' },
  { key: 'D', text: '' },
])

async function load() {
  questions.value = await api<Question[]>('/questions')
}

async function save() {
  error.value = ''
  try {
    await api('/questions', {
      method: 'POST',
      body: JSON.stringify({ text: text.value, correctChoiceKey: correctChoiceKey.value, choices }),
    })
    cancel()
    await load()
  } catch (err) {
    error.value = err instanceof Error ? err.message : 'Cannot save.'
  }
}

async function remove(id: number) {
  await api(`/questions/${id}`, { method: 'DELETE' })
  await load()
}

function cancel() {
  adding.value = false
  text.value = ''
  correctChoiceKey.value = 'A'
  choices.forEach((choice) => (choice.text = ''))
}

onMounted(load)
</script>
