<template>
  <section class="page">
    <p class="eyebrow">IT09</p>
    <h1>Comments</h1>

    <div class="exam-frame">
      <div class="exam-title">IT 09-1</div>
      <div class="exam-body social-post">
        <div class="post-author">
          <span class="avatar">C</span>
          <div>
            <strong>Change can</strong>
            <small>16 October 2021 16:00</small>
          </div>
        </div>

        <img src="../assets/comment-post.svg" alt="Whale illustration" class="post-image" />

        <div class="comment-row">
          <span class="avatar">B</span>
          <label>
            <strong>Blend 285</strong>
            <input v-model="message" placeholder="Comment" @keydown.enter.prevent="submit" />
          </label>
        </div>

        <div class="comment-list">
          <article v-for="comment in comments" :key="comment.id" class="comment-row">
            <span class="avatar">B</span>
            <div>
              <strong>{{ comment.displayName }}</strong>
              <p>{{ comment.message }}</p>
            </div>
          </article>
        </div>
      </div>
    </div>
  </section>
</template>

<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { api, type CommentEntry } from '../lib/api'

const message = ref('')
const comments = ref<CommentEntry[]>([])

async function load() {
  comments.value = await api<CommentEntry[]>('/comments')
}

async function submit() {
  if (!message.value.trim()) return
  await api('/comments', { method: 'POST', body: JSON.stringify({ displayName: 'Blend 285', message: message.value }) })
  message.value = ''
  await load()
}

onMounted(load)
</script>
