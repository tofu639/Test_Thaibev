<template>
  <section class="page">
    <p class="eyebrow">IT03</p>
    <h1>Approval Documents</h1>

    <div class="exam-frame">
      <div class="exam-title">IT 03-1</div>
      <div class="exam-body">
        <div class="actions">
          <button @click="openSelected('approve')">อนุมัติ</button>
          <button class="danger" @click="openSelected('reject')">ไม่อนุมัติ</button>
        </div>

        <table>
          <thead>
            <tr>
              <th></th>
              <th>รายการ</th>
              <th>เหตุผล</th>
              <th>สถานะเอกสาร</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="document in documents" :key="document.id">
              <td>
                <input
                  v-model="selectedDocumentId"
                  type="radio"
                  :value="document.id"
                  :disabled="document.status !== 1"
                />
              </td>
              <td>{{ document.title }}</td>
              <td>{{ document.reason }}</td>
              <td><span class="badge">{{ statusText(document.status) }}</span></td>
            </tr>
          </tbody>
        </table>
        <p class="error">{{ error }}</p>
      </div>
    </div>

    <dialog :open="!!activeDocument">
      <form class="modal" @submit.prevent="submitDecision">
        <h2>{{ mode === 'approve' ? 'ยืนยันการอนุมัติ' : 'ยืนยันการไม่อนุมัติ' }}</h2>
        <p>{{ activeDocument?.title }}</p>
        <label>เหตุผล <textarea v-model="reason" required /></label>
        <p class="error">{{ modalError }}</p>
        <div class="actions">
          <button>{{ mode === 'approve' ? 'อนุมัติ' : 'ไม่อนุมัติ' }}</button>
          <button type="button" class="danger" @click="close">ยกเลิก</button>
        </div>
      </form>
    </dialog>
  </section>
</template>

<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { api, type ApprovalDocument } from '../lib/api'

const documents = ref<ApprovalDocument[]>([])
const activeDocument = ref<ApprovalDocument | null>(null)
const selectedDocumentId = ref<number | null>(null)
const mode = ref<'approve' | 'reject'>('approve')
const reason = ref('')
const error = ref('')
const modalError = ref('')

async function load() {
  documents.value = await api<ApprovalDocument[]>('/approvals')
}

function statusText(status: number) {
  return status === 1 ? 'รออนุมัติ' : status === 2 ? 'อนุมัติ' : 'ไม่อนุมัติ'
}

function openSelected(nextMode: 'approve' | 'reject') {
  const document = documents.value.find((item) => item.id === selectedDocumentId.value)
  if (!document || document.status !== 1) {
    error.value = 'กรุณาเลือกรายการที่รออนุมัติ'
    return
  }

  activeDocument.value = document
  mode.value = nextMode
  reason.value = ''
  error.value = ''
  modalError.value = ''
}

async function submitDecision() {
  if (!activeDocument.value) return
  try {
    await api(`/approvals/${activeDocument.value.id}/${mode.value}`, {
      method: 'POST',
      body: JSON.stringify({ reason: reason.value }),
    })
    close()
    selectedDocumentId.value = null
    await load()
  } catch (err) {
    modalError.value = err instanceof Error ? err.message : 'Cannot update.'
  }
}

function close() {
  activeDocument.value = null
}

onMounted(load)
</script>
