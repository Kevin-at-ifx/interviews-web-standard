// composables/useApi.ts
export function useApi() {
  const config = useRuntimeConfig();
  const baseURL = config.public.apiBase;

  const api = $fetch.create({
    baseURL,
onRequest({ options }) {
  (options.headers as any) = {
    ...(options.headers as any),
    'Content-Type': 'application/json'
      };
    },
  });

  return { api };
}
