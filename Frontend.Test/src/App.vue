<template>
  <div class="app-shell">
    <aside class="sidebar">
      <div class="brand">
        <span class="brand-mark">EX</span>
        <div>
          <strong>DbExam</strong>
          <small>Vue + .NET 9</small>
        </div>
      </div>

      <nav aria-label="Main navigation">
        <RouterLink v-for="item in modules" :key="item.path" :to="item.path">
          {{ item.label }}
        </RouterLink>
      </nav>
    </aside>

    <main class="content">
      <RouterView />
    </main>
  </div>
</template>

<script setup lang="ts">
const modules = [
  { path: '/', label: 'Overview' },
  { path: '/it01', label: 'IT01 People' },
  { path: '/it02', label: 'IT02 Auth' },
  { path: '/it03', label: 'IT03 Approval' },
  { path: '/it04', label: 'IT04 Profile' },
  { path: '/it05', label: 'IT05 Queue' },
  { path: '/it06', label: 'IT06 Barcode' },
  { path: '/it07', label: 'IT07 QR' },
  { path: '/it08', label: 'IT08 Questions' },
  { path: '/it09', label: 'IT09 Comments' },
  { path: '/it10', label: 'IT10 Quiz' },
]
</script>
