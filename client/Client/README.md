# Nuxt Tasks Client

A minimal Nuxt 3 frontend for your ASP.NET API.

## Setup

1. Ensure your API is running and accessible, e.g. `http://localhost:5000`.
2. Install dependencies:

   ```bash
   npm i
   ```

3. Run in dev:

   ```bash
   NUXT_PUBLIC_API_BASE=http://localhost:5000 npm run dev
   ```

Or create a `.env` file with:

```env
NUXT_PUBLIC_API_BASE=http://localhost:5000
```

## What it does

- View, add, edit, delete **tasks** and **tags**
- Assign **tags** to tasks (uses `POST /api/tasks/{id}/tags` with array of GUIDs)
- Clean Tailwind UI

## Notes

- DTOs are aligned to your controllers:
  - CreateTaskDto: `{ title, description }`
  - CreateTagDto: `{ name }`
- Task model assumes optional `tags` array in GET responses. If your API does not include it,
  the UI will still work; selected tags will be shown after you assign or after refreshing.
