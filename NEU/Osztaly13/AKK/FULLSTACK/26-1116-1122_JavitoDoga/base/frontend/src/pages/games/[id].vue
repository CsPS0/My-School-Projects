<script setup>
import { ref, onMounted, watch } from 'vue'
import { useRoute } from 'vue-router'
import BaseLayout from '@layouts/BaseLayout.vue'
import Info from '@components/Info.vue'
import PlatformBadge from '@components/PlatformBadge.vue'
import { api } from '@utils/http.mjs'

const route = useRoute()
const game = ref(null)
const loading = ref(true)

async function loadGame() {
  loading.value = true
  try {
    const response = await api.get(`/api/games/${route.params.id}`)
    game.value = response.data.data
  } catch {
    game.value = null
  }
  loading.value = false
}

onMounted(() => {
  loadGame()
})

watch(() => route.params.id, () => {
  loadGame()
})
</script>

<template>
  <BaseLayout>
    <Info v-if="loading" :important="false" class="my-6">Page loading...</Info>
    <Info v-else-if="!game" :important="true" class="my-6">No game found.</Info>
    <div v-if="!loading && game" class="grid grid-cols-1 gap-6 md:grid-cols-2 my-6">
      <div>
        <img :src="game.cover" :alt="game.name" class="w-full rounded-xl">
      </div>
      <div class="flex flex-col gap-4">
        <h1 class="text-2xl font-bold flex align-center gap-4">
          {{ game.name }}
          <span><PlatformBadge :platform="game.platform" /></span>
        </h1>
        <div class="flex flex-wrap gap-2">
          <p class="text-xs font-medium uppercase tracking-wide text-slate-500 dark:text-slate-400">
            {{ game.series }}
          </p>
        </div>
        <p class="text-gray-600 dark:text-gray-400">
          {{ game.description }}
        </p>
        <div class="space-y-2">
          <p><strong>Publisher:</strong> {{ game.publisher }}</p>
          <p><strong>Released:</strong> {{ game.release_date }}</p>
          <p><strong>Type:</strong> {{ game.platform_type }}</p>
        </div>
      </div>
    </div>
  </BaseLayout>
</template>

<route lang="yaml">
name: games.show
meta:
  title: Game page
</route>
