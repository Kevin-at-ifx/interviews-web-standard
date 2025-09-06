<script setup lang="ts">
import TaskForm from '@/components/TaskForm.vue'
import TaskList from '@/components/TaskList.vue'

const { tasks, fetchTasks, createTask, updateTask, deleteTask, assignTags } = useTasks();
const { tags, fetchTags } = useTags();

onMounted(async () => {
  await Promise.all([fetchTasks(), fetchTags()]);
});

const busy = computed(() => false);
</script>

<template>
  <div class="space-y-4">
    <TaskForm @submit="createTask" />
    <div class="card">
      <div class="flex items-center justify-between mb-3">
        <h2 class="text-lg font-semibold">Tasks</h2>
        <button class="btn btn-outline" @click="() => { fetchTasks(); fetchTags(); }">Refresh</button>
      </div>

      <div v-if="tasks.length">
        <TaskList
          :tasks="tasks"
          :all-tags="tags"
          @update="(id, dto) => updateTask(id, dto)"
          @delete="(id) => deleteTask(id)"
          @assign="(id, tagIds) => assignTags(id, tagIds)"
        />
      </div>
      <p v-else class="text-sm text-gray-500">No tasks yet.</p>
    </div>
  </div>
</template>
