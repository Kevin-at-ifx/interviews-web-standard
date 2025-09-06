<script setup lang="ts">
import type { Tag } from '@/types'

const props = defineProps<{ tags: Tag[] }>();
const emit = defineEmits<{
  (e: 'update', id: string, dto: { name: string }): void
  (e: 'delete', id: string): void
}>();

const editing = ref<string | null>(null);
const local = ref<Record<string, { name: string }>>({});

function startEdit(tag: Tag) {
  editing.value = tag.id;
  local.value[tag.id] = { name: tag.name };
}
function save(id: string) {
  emit('update', id, { name: local.value[id].name });
  editing.value = null;
}
</script>

<template>
  <div class="space-y-3">
    <div v-for="t in props.tags" :key="t.id" class="card flex items-center justify-between gap-3">
      <div class="flex-1">
        <div v-if="editing === t.id">
          <input v-model="local[t.id].name" class="input" />
        </div>
        <div v-else>
          <h3 class="font-medium">{{ t.name }}</h3>
        </div>
      </div>
      <div class="flex gap-2">
        <button v-if="editing === t.id" class="btn-primary" @click="save(t.id)">Save</button>
        <button v-else class="btn btn-outline" @click="startEdit(t)">Edit</button>
        <button class="btn btn-outline" @click="$emit('delete', t.id)">Delete</button>
      </div>
    </div>
    <p v-if="!props.tags?.length" class="text-sm text-gray-500">No tags yet</p>
  </div>
</template>
