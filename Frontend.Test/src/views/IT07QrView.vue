<template>
  <section class="page">
    <p class="eyebrow">IT07</p>
    <h1>QR Product Codes</h1>

    <div class="exam-frame">
      <div class="exam-title">IT 07-1</div>
      <div class="exam-body">
        <form class="inline-form" @submit.prevent="add">
          <label>รหัสสินค้า <input v-model="code" maxlength="35" placeholder="XXXXX-XXXXX-XXXXX-XXXXX-XXXXX-XXXXX" required /></label>
          <button>Add</button>
        </form>
        <p class="error">{{ error }}</p>

        <table>
          <thead>
            <tr><th>Id</th><th>รหัสสินค้า (35 หลัก)</th><th>View</th><th>Delete</th></tr>
          </thead>
          <tbody>
            <tr v-for="product in products" :key="product.id">
              <td>{{ product.id }}</td>
              <td>{{ product.code }}</td>
              <td><button class="secondary" @click="showQr(product)">QR</button></td>
              <td><button class="danger" @click="remove(product)">ลบ</button></td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>

    <dialog :open="!!qrCode">
      <div class="modal">
        <h2>QRCode</h2>
        <img v-if="qrImage" :src="qrImage" alt="QR code" class="qr-image" />
        <p>{{ qrCode }}</p>
        <div class="actions"><button class="secondary" @click="qrCode = ''">Close</button></div>
      </div>
    </dialog>
  </section>
</template>

<script setup lang="ts">
import QRCode from 'qrcode'
import { onMounted, ref } from 'vue'
import { api, type Product } from '../lib/api'

const products = ref<Product[]>([])
const code = ref('')
const error = ref('')
const qrCode = ref('')
const qrImage = ref('')

async function load() {
  products.value = await api<Product[]>('/qr-products')
}

async function add() {
  error.value = ''
  try {
    await api('/qr-products', { method: 'POST', body: JSON.stringify({ code: code.value }) })
    code.value = ''
    await load()
  } catch (err) {
    error.value = err instanceof Error ? err.message : 'Cannot add.'
  }
}

async function showQr(product: Product) {
  qrCode.value = product.code
  qrImage.value = await QRCode.toDataURL(product.code, { width: 220 })
}

async function remove(product: Product) {
  if (!confirm(`ต้องการลบข้อมูลรหัสสินค้า ${product.code} หรือไม่ ?`)) return
  await api(`/qr-products/${product.id}`, { method: 'DELETE' })
  await load()
}

onMounted(load)
</script>
