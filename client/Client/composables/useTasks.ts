import type { Task, CreateTaskDto } from '@/types'

export function useTasks() {
  const { api } = useApi();
  const tasks = ref<Task[]>([]);
  const loading = ref(false);
  const error = ref<string | null>(null);

  async function fetchTasks() {
    loading.value = true;
    error.value = null;
    try {
      tasks.value = await api<Task[]>('/api/tasks');
    } catch (e: any) {
      error.value = e?.data || e?.message || 'Failed to fetch tasks';
    } finally {
      loading.value = false;
    }
  }

  async function createTask(dto: CreateTaskDto) {
    const created = await api<Task>('/api/tasks', { method: 'POST', body: dto });
    tasks.value.unshift(created);
    return created;
  }

  async function updateTask(id: string, dto: CreateTaskDto) {
    await api(`/api/tasks/${id}`, { method: 'PUT', body: dto });
    const idx = tasks.value.findIndex(t => t.id === id);
    if (idx !== -1) tasks.value[idx] = { ...tasks.value[idx], ...dto };
  }

  async function deleteTask(id: string) {
    await api(`/api/tasks/${id}`, { method: 'DELETE' });
    tasks.value = tasks.value.filter(t => t.id !== id);
  }

  async function assignTags(taskId: string, tagIds: string[]) {
    await api(`/api/tasks/${taskId}/tags`, { method: 'POST', body: tagIds });
    // After successful association, refresh just this task (optional best-effort)
    try {
      const updated = await api<Task>(`/api/tasks/${taskId}`);
      const idx = tasks.value.findIndex(t => t.id === taskId);
      if (idx !== -1) tasks.value[idx] = updated;
    } catch { /* ignore */ }
  }

  return { tasks, loading, error, fetchTasks, createTask, updateTask, deleteTask, assignTags };
}
