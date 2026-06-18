<template>
  <section class="page">
    <div class="exam-frame">
      <div class="exam-title">IT 01-1</div>
      <div class="exam-body">
        <div class="page-head">
          <div>
            <p class="eyebrow">ข้อมูลบุคคล</p>
            <h1>People</h1>
          </div>
          <button @click="openAdd">Add</button>
        </div>

        <table>
          <thead>
            <tr>
              <th>Id</th>
              <th>ชื่อ-สกุล</th>
              <th>ที่อยู่</th>
              <th>วันเกิด</th>
              <th>อายุ</th>
              <th>Action</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="person in people" :key="person.id">
              <td>{{ person.id }}</td>
              <td>{{ person.fullName }}</td>
              <td>{{ person.address }}</td>
              <td>{{ person.birthDate }}</td>
              <td>{{ person.age }}</td>
              <td><button class="secondary" @click="viewPerson(person.id)">View</button></td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>

    <dialog :open="showAdd">
      <form class="modal" @submit.prevent="addPerson">
        <h2>IT 01-2</h2>
        <label>ชื่อ-สกุล <input v-model="form.fullName" required /></label>
        <label>วันเกิด <input v-model="form.birthDate" type="date" required /></label>
        <label>{{ agePreviewLabel }}</label>
        <label>ที่อยู่ <textarea v-model="form.address" required /></label>
        <p class="error">{{ error }}</p>
        <div class="actions">
          <button type="submit">บันทึก</button>
          <button type="button" class="danger" @click="closeAdd">ยกเลิก</button>
        </div>
      </form>
    </dialog>

    <dialog :open="!!selected">
      <div v-if="selected" class="modal">
        <h2>IT 01-3</h2>
        <label>ชื่อ-สกุล <input :value="selected.fullName" readonly /></label>
        <label>วันเกิด <input :value="selected.birthDate" readonly /></label>
        <label>อายุ <input :value="selected.age" readonly /></label>
        <label>ที่อยู่ <textarea :value="selected.address" readonly /></label>
        <div class="actions">
          <button class="danger" @click="selected = null">ปิด</button>
        </div>
      </div>
    </dialog>
  </section>
</template>

<script setup lang="ts">
import { computed, onMounted, reactive, ref } from 'vue'
import { api, type Person } from '../lib/api'

const people = ref<Person[]>([])
const selected = ref<Person | null>(null)
const showAdd = ref(false)
const error = ref('')
const form = reactive({ fullName: '', birthDate: '', address: '' })
const agePreviewLabel = computed(() => {
  const age = calculateAge(form.birthDate)
  return age === null ? 'อายุ - ปี' : `อายุ ${age} ปี`
})

async function load() {
  people.value = await api<Person[]>('/people')
}

async function addPerson() {
  error.value = ''
  try {
    await api<Person>('/people', { method: 'POST', body: JSON.stringify(form) })
    closeAdd()
    await load()
  } catch (err) {
    error.value = err instanceof Error ? err.message : 'Cannot save.'
  }
}

async function viewPerson(id: number) {
  selected.value = await api<Person>(`/people/${id}`)
}

function openAdd() {
  error.value = ''
  Object.assign(form, { fullName: '', birthDate: '', address: '' })
  showAdd.value = true
}

function closeAdd() {
  error.value = ''
  showAdd.value = false
  Object.assign(form, { fullName: '', birthDate: '', address: '' })
}

function calculateAge(value: string) {
  if (!value) return null
  const birthDate = new Date(value)
  if (Number.isNaN(birthDate.getTime())) return null
  const today = new Date()
  let age = today.getFullYear() - birthDate.getFullYear()
  const hasBirthdayPassed =
    today.getMonth() > birthDate.getMonth() ||
    (today.getMonth() === birthDate.getMonth() && today.getDate() >= birthDate.getDate())
  if (!hasBirthdayPassed) age -= 1
  return Math.max(age, 0)
}

onMounted(load)
</script>
