import type { Tag, CreateTagDto } from '@/types'

export function useTags() {
  const { api } = useApi();
  const tags = ref<Tag[]>([]);
  const loading = ref(false);
  const error = ref<string | null>(null);

  async function fetchTags() {
    loading.value = true;
    error.value = null;
    try {
      tags.value = await api<Tag[]>('/api/tags');
    } catch (e: any) {
      error.value = e?.data || e?.message || 'Failed to fetch tags';
    } finally {
      loading.value = false;
    }
  }

  async function createTag(dto: CreateTagDto) {
    const created = await api<Tag>('/api/tags', { method: 'POST', body: dto });
    tags.value.unshift(created);
    return created;
  }

  async function updateTag(id: string, dto: CreateTagDto) {
    await api(`/api/tags/${id}`, { method: 'PUT', body: dto });
    const idx = tags.value.findIndex(t => t.id === id);
    if (idx !== -1) tags.value[idx] = { ...tags.value[idx], ...dto };
  }

  async function deleteTag(id: string) {
    await api(`/api/tags/${id}`, { method: 'DELETE' });
    tags.value = tags.value.filter(t => t.id !== id);
  }

  async function getTasksForTag(id: string) {
    return await api(`/api/tags/${id}/tasks`);
  }

  return { tags, loading, error, fetchTags, createTag, updateTag, deleteTag, getTasksForTag };
}
