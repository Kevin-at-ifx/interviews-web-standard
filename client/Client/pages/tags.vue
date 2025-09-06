<script setup lang="ts">
import TagForm from '@/components/TagForm.vue'
import TagList from '@/components/TagList.vue'

const { tags, fetchTags, createTag, updateTag, deleteTag } = useTags();

onMounted(fetchTags);
</script>

<template>
  <div class="space-y-4">
    <TagForm @submit="createTag" />
    <div class="card">
      <div class="flex items-center justify-between mb-3">
        <h2 class="text-lg font-semibold">Tags</h2>
        <button class="btn btn-outline" @click="fetchTags">Refresh</button>
      </div>

      <TagList
        :tags="tags"
        @update="(id, dto) => updateTag(id, dto)"
        @delete="(id) => deleteTag(id)"
      />
    </div>
  </div>
</template>
