<template>
  <section class="page">
    <p class="eyebrow">IT04</p>
    <h1>Profile Form</h1>

    <div class="exam-frame">
      <div class="exam-title">IT 04-1</div>
      <div class="exam-body">
        <form class="form-grid" @submit.prevent="save">
          <label>First Name <input v-model="firstName" required /></label>
          <label>Last Name <input v-model="lastName" required /></label>
          <label>Email <input v-model="form.email" type="email" required /></label>
          <label>Phone <input v-model="form.phone" required pattern="[0-9+\\-\\s]{8,20}" /></label>
          <label>Profile <input :key="fileInputKey" type="file" accept="image/*" required @change="readFile" /></label>
          <label>Birth Day <input v-model="birthdayText" required placeholder="dd/mm/yyyy" /></label>
          <label>
            Occupation
            <select v-model="form.occupation" required>
              <option value="">Select</option>
              <option v-for="occupation in occupations" :key="occupation">{{ occupation }}</option>
            </select>
          </label>
          <fieldset class="sex-group">
            <legend>Sex</legend>
            <label class="radio-line"><input v-model="sex" type="radio" value="Male" required /> Male</label>
            <label class="radio-line"><input v-model="sex" type="radio" value="Female" required /> Female</label>
          </fieldset>
          <div class="actions">
            <button>Save</button>
            <button type="button" class="secondary" @click="clear">Clear</button>
          </div>
        </form>
      </div>
    </div>

    <p class="notice">{{ message }}</p>
    <p class="error">{{ error }}</p>
  </section>
</template>

<script setup lang="ts">
import { onMounted, reactive, ref } from 'vue'
import { api, toIsoDateFromThaiInput } from '../lib/api'

const occupations = ref<string[]>([])
const birthdayText = ref('')
const firstName = ref('')
const lastName = ref('')
const sex = ref('')
const fileInputKey = ref(0)
const message = ref('')
const error = ref('')
const form = reactive({
  fullName: '',
  email: '',
  phone: '',
  birthDate: '',
  occupation: '',
  profileBase64: '',
})

async function save() {
  message.value = ''
  error.value = ''
  try {
    form.fullName = `${firstName.value.trim()} ${lastName.value.trim()}`.trim()
    form.birthDate = toIsoDateFromThaiInput(birthdayText.value)
    const result = await api<{ id: number; message: string }>('/profiles', {
      method: 'POST',
      body: JSON.stringify(form),
    })
    clear()
    message.value = `save data success id : ${result.id}`
  } catch (err) {
    error.value = err instanceof Error ? err.message : 'Cannot save.'
  }
}

function readFile(event: Event) {
  const input = event.target as HTMLInputElement
  const file = input.files?.[0]
  if (!file) return
  const reader = new FileReader()
  reader.onload = () => {
    form.profileBase64 = String(reader.result)
  }
  reader.readAsDataURL(file)
}

function clear() {
  Object.assign(form, { fullName: '', email: '', phone: '', birthDate: '', occupation: '', profileBase64: '' })
  birthdayText.value = ''
  firstName.value = ''
  lastName.value = ''
  sex.value = ''
  fileInputKey.value += 1
}

onMounted(async () => {
  occupations.value = await api<string[]>('/profiles/occupations')
})
</script>
