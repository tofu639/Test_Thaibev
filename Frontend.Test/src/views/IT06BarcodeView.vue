<template>
  <section class="page">
    <p class="eyebrow">IT06</p>
    <h1>Code 39 Barcode</h1>

    <div class="exam-frame">
      <div class="exam-title">IT 06-1</div>
      <div class="exam-body">
        <form class="inline-form" @submit.prevent="add">
          <label>รหัสสินค้า <input v-model="code" maxlength="19" placeholder="XXXX-XXXX-XXXX-XXXX" required /></label>
          <button>Add</button>
        </form>
        <p class="error">{{ error }}</p>

        <table>
          <thead>
            <tr><th>Id</th><th>รหัสสินค้า (16 หลัก)</th><th>บาร์โค้ดสินค้า</th><th>Action</th></tr>
          </thead>
          <tbody>
            <tr v-for="product in products" :key="product.id">
              <td>{{ product.id }}</td>
              <td>{{ product.code }}</td>
              <td><svg :data-code="product.code" class="barcode"></svg></td>
              <td><button class="danger" @click="remove(product)">ลบ</button></td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>
  </section>
</template>

<script setup lang="ts">
import JsBarcode from 'jsbarcode'
import { nextTick, onMounted, ref } from 'vue'
import { api, type Product } from '../lib/api'

const products = ref<Product[]>([])
const code = ref('')
const error = ref('')

async function load() {
  products.value = await api<Product[]>('/barcode-products')
  await nextTick()
  document.querySelectorAll<SVGElement>('svg.barcode').forEach((element) => {
    JsBarcode(element, element.dataset.code ?? '', { format: 'CODE39', height: 44, displayValue: false })
  })
}

async function add() {
  error.value = ''
  try {
    await api('/barcode-products', { method: 'POST', body: JSON.stringify({ code: code.value }) })
    code.value = ''
    await load()
  } catch (err) {
    error.value = err instanceof Error ? err.message : 'Cannot add.'
  }
}

async function remove(product: Product) {
  if (!confirm(`ต้องการลบข้อมูลรหัสสินค้า ${product.code} หรือไม่ ?`)) return
  await api(`/barcode-products/${product.id}`, { method: 'DELETE' })
  await load()
}

onMounted(load)
</script>
