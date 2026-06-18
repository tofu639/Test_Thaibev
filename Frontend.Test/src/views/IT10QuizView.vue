<template>
  <section class="page">
    <p class="eyebrow">IT10</p>
    <h1>Quiz</h1>

    <div class="exam-frame">
      <div class="exam-title">{{ result ? 'IT 10-2' : 'IT 10-1' }}</div>
      <div class="exam-body">
        <section v-if="result" class="result">
          <label>ชื่อ-สกุล <input :value="result.examineeName" readonly /></label>
          <article v-for="question in questions" :key="question.id" class="question">
            <h2>{{ question.number }}. {{ question.text }}</h2>
            <label v-for="choice in parseChoices(question)" :key="choice.key" class="radio-line">
              <input
                type="radio"
                :name="`result-q-${question.id}`"
                :checked="answers[question.id] === choice.key"
                disabled
              />
              {{ choice.text }}
            </label>
          </article>
          <div class="actions">
            <button @click="retake">สอบอีกครั้ง</button>
            <p>คุณ {{ result.examineeName }} สอบได้คะแนน {{ result.score }} / {{ result.totalQuestions }}</p>
          </div>
        </section>

        <form v-else @submit.prevent="submit">
          <label>ชื่อ-สกุล <input v-model="examineeName" required /></label>
          <article v-for="question in questions" :key="question.id" class="question">
            <h2>{{ question.number }}. {{ question.text }}</h2>
            <label v-for="choice in parseChoices(question)" :key="choice.key" class="radio-line">
              <input v-model="answers[question.id]" type="radio" :name="`q-${question.id}`" :value="choice.key" required />
              {{ choice.text }}
            </label>
          </article>
          <button>ส่งข้อสอบ</button>
        </form>
      </div>
    </div>
  </section>
</template>

<script setup lang="ts">
import { onMounted, reactive, ref } from 'vue'
import { api, parseChoices, type Question } from '../lib/api'

const questions = ref<Question[]>([])
const answers = reactive<Record<number, string>>({})
const examineeName = ref('')
const result = ref<{ examineeName: string; score: number; totalQuestions: number } | null>(null)

async function load() {
  questions.value = await api<Question[]>('/quiz/questions')
}

async function submit() {
  result.value = await api('/quiz/submit', {
    method: 'POST',
    body: JSON.stringify({ examineeName: examineeName.value, answers }),
  })
}

function retake() {
  result.value = null
  examineeName.value = ''
  Object.keys(answers).forEach((key) => delete answers[Number(key)])
}

onMounted(load)
</script>
