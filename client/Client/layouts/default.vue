<template>
  <div class="min-h-screen bg-gray-100">
    <nav class="bg-white border-b sticky top-0 z-10">
      <div class="max-w-5xl mx-auto px-4 py-3 flex items-center gap-4">
        <h1 class="text-xl font-semibold">Tasks Client</h1>
        <NuxtLink to="/" class="px-3 py-2 rounded-lg hover:bg-gray-100" exact>Tasks</NuxtLink>
        <NuxtLink to="/tags" class="px-3 py-2 rounded-lg hover:bg-gray-100">Tags</NuxtLink>
      </div>
    </nav>
    <main class="max-w-5xl mx-auto p-4">
      <slot />
    </main>
  </div>
</template>
