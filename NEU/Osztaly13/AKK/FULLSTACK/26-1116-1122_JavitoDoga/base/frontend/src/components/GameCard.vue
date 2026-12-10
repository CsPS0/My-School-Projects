<script setup>
import { RouterLink } from 'vue-router'
import PlatformBadge from '@components/PlatformBadge.vue'

defineProps({
  game: {
    type: Object,
    required: true
  }
})
</script>

<template>
  <article
    class="border-slate-300 card flex h-full min-w-0 flex-col overflow-hidden rounded-xl border-2 bg-white shadow-sm transition-shadow hover:shadow-lg dark:bg-slate-900">
    <div class="aspect-[4/3] overflow-hidden bg-slate-100 dark:bg-slate-800">
      <img :src="game.cover" :alt="game.name" class="h-full w-full object-cover" loading="lazy">
    </div>
    <div class="flex flex-1 flex-col gap-3 p-4">
      <div>
        <p class="text-xs font-medium uppercase tracking-wide text-slate-500 dark:text-slate-400">
          {{ game.series }}
        </p>
        <h3 class="font-bold text-lg text-slate-900 mt-1">
          {{ game.name }}
        </h3>
      </div>
      <PlatformBadge :platform="game.platform" />
      <p class="line-clamp-3 text-sm text-slate-600 dark:text-slate-300">
        {{ game.description }}
      </p>
      <RouterLink
        :to="{ name: 'games.show', params: { id: game.id } }"
        class="bg-slate-600 text-white inline-flex items-center self-end justify-end rounded-full px-4 py-3 text-xs font-semibold">
        Play {{ game.name }} ▶
      </RouterLink>
      <dl class="mt-auto space-y-1 border-t border-slate-200 pt-3 text-sm dark:border-slate-700">
        <div class="flex justify-between gap-2">
          <dt class="text-slate-500 dark:text-slate-400">Publisher</dt>
          <dd class="text-right font-medium text-slate-800 dark:text-slate-100">
            {{ game.publisher }}
          </dd>
        </div>
        <div class="flex justify-between gap-2">
          <dt class="text-slate-500 dark:text-slate-400">Released</dt>
          <dd class="text-right font-medium text-slate-800 dark:text-slate-100">
            {{ game.release_date }}
          </dd>
        </div>
      </dl>
    </div>
  </article>
</template>
