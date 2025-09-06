<script setup lang="ts">
import type { Tag } from '@/types'

const props = defineProps<{
  all: Tag[]
  modelValue: string[]
  disabled?: boolean
}>()

const emit = defineEmits<{ (e: 'update:modelValue', v: string[]): void }>();

const selected = ref<string[]>([...props.modelValue || []]);

watch(() => props.modelValue, (v) => { selected.value = [...(v || [])] });

function toggle(id: string) {
  const set = new Set(selected.value);
  if (set.has(id)) set.delete(id); else set.add(id);
  const arr = Array.from(set);
  selected.value = arr;
  emit('update:modelValue', arr);
}
</script>

<template>
  <div class="flex flex-wrap gap-2">
    <button
      v-for="t in props.all"
      :key="t.id"
      type="button"
      class="btn btn-outline"
      :class="selected.includes(t.id) ? 'ring-2 ring-blue-500' : ''"
      @click="!props.disabled && toggle(t.id)"
    >
      {{ t.name }}
    </button>
    <span v-if="!props.all?.length" class="text-sm text-gray-500">No tags yet</span>
  </div>
</template>
