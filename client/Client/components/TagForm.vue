<script setup lang="ts">
import type { CreateTagDto } from '@/types'

const emit = defineEmits<{ (e: 'submit', dto: CreateTagDto): void }>();

const name = ref('');

function onSubmit() {
  if (!name.value.trim()) return;
  emit('submit', { name: name.value.trim() });
  name.value = '';
}
</script>

<template>
  <form @submit.prevent="onSubmit" class="card space-y-3">
    <div>
      <label class="label">Tag name</label>
      <input v-model="name" class="input" placeholder="e.g. Urgent" />
    </div>
    <div>
      <button class="btn-primary" type="submit">Add Tag</button>
    </div>
  </form>
</template>
