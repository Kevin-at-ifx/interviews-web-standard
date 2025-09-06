<script setup lang="ts">
import type { Task } from '@/types'

const props = defineProps<{
  tasks: Task[]
  allTagIdsByTask?: Record<string, string[]>
  allTags: { id: string, name: string }[]
}>()

const emit = defineEmits<{
  (e: 'update', id: string, dto: { title: string, description?: string | null }): void
  (e: 'delete', id: string): void
  (e: 'assign', id: string, tagIds: string[]): void
}>()

const editing = ref<string | null>(null);
const local = ref<Record<string, { title: string; description: string | null }>>({});

function startEdit(t: Task) {
  editing.value = t.id;
  local.value[t.id] = { title: t.title, description: t.description || null };
}
function save(id: string) {
  const dto = local.value[id];
  emit('update', id, { title: dto.title, description: dto.description });
  editing.value = null;
}
</script>

<template>
  <div class="space-y-3">
    <div v-for="t in props.tasks" :key="t.id" class="card">
      <div class="flex items-start justify-between gap-3">
        <div class="flex-1">
          <div v-if="editing === t.id" class="space-y-2">
            <input v-model="local[t.id].title" class="input" />
            <textarea v-model="local[t.id].description" class="input" rows="2" />
          </div>
          <div v-else>
            <h3 class="font-semibold text-lg">{{ t.title }}</h3>
            <p v-if="t.description" class="text-gray-600">{{ t.description }}</p>
          </div>
        </div>
        <div class="flex gap-2">
          <button v-if="editing === t.id" class="btn-primary" @click="save(t.id)">Save</button>
          <button v-else class="btn btn-outline" @click="startEdit(t)">Edit</button>
          <button class="btn btn-outline" @click="$emit('delete', t.id)">Delete</button>
        </div>
      </div>
      <div class="mt-3 border-t pt-3">
        <p class="label mb-2">Tags</p>
<TagMultiSelect
  :all="props.allTags"
  :model-value="(t.tags || []).map(x => x.id)"
  @update:modelValue="(ids: string[]) => $emit('assign', t.id, ids)"
/>
      </div>
    </div>
    <p v-if="!props.tasks?.length" class="text-sm text-gray-500">No tasks yet</p>
  </div>
</template>
