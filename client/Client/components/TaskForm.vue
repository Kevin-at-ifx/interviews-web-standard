<script setup lang="ts">
import type { CreateTaskDto } from '@/types'

const emit = defineEmits<{ (e: 'submit', dto: CreateTaskDto): void }>();

const title = ref('');
const description = ref('');

function onSubmit() {
  if (!title.value.trim()) return;
  emit('submit', { title: title.value.trim(), description: description.value.trim() || null });
  title.value = '';
  description.value = '';
}
</script>

<template>
  <form @submit.prevent="onSubmit" class="card space-y-3">
    <div>
      <label class="label">Title</label>
      <input v-model="title" class="input" placeholder="Task title" />
    </div>
    <div>
      <label class="label">Description</label>
      <textarea v-model="description" class="input" rows="3" placeholder="Optional description"></textarea>
    </div>
    <div class="flex gap-2">
      <button class="btn-primary" type="submit">Add Task</button>
    </div>
  </form>
</template>
