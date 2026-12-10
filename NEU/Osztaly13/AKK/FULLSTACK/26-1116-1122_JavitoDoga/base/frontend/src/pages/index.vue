<script setup>
import { ref, reactive, computed, onMounted } from 'vue'
import BaseLayout from '@layouts/BaseLayout.vue'
import GameCard from '@components/GameCard.vue'
import Info from '@components/Info.vue'
import { api } from '@utils/http.mjs'

const games = ref([])
const loading = ref(true)

const platforms = [
  'Game Boy Color',
  'MS-DOS',
  'PlayStation',
  'Windows',
  'Dreamcast',
  'Android',
  'iOS',
  'macOS',
  'PlayStation 2',
  'PlayStation 3',
  'PlayStation 4',
  'Xbox',
  'Xbox 360',
  'PlayStation 5',
  'Xbox One',
  'Xbox Series X/S',
  'Nintendo DS',
  'PlayStation Portable',
  'PlayStation Vita',
  'Linux',
  'Nintendo Switch',
  'Meta Quest 2',
  'Meta Quest 3',
  'PlayStation VR2',
  'Windows VR'
]

const search = reactive({
  name: '',
  platform: ''
})

async function loadGames() {
  const response = await api.get('/api/games')
  games.value = response.data.data
  loading.value = false
}

onMounted(() => {
  loadGames()
})

const filteredGames = computed(() => {
  return games.value.filter(game => {
    const matchesName = search.name === '' || game.name.toLowerCase().includes(search.name.toLowerCase())
    const matchesPlatform = search.platform === '' || game.platform === search.platform
    return matchesName && matchesPlatform
  })
})
</script>

<template>
  <BaseLayout>
    <form class="flex flex-col gap-3 sm:flex-row sm:items-end my-6" @submit.prevent>
      <label class="block flex-1">
        <span class="mb-1.5 block text-sm font-medium text-slate-700 dark:text-slate-200"> Name </span>

        <input type="search" id="name" v-model="search.name" placeholder="e.g. Grand Theft Auto, Metro..."
          class="w-full rounded-lg border border-slate-300 bg-white px-3 py-2.5 text-sm text-slate-900 outline-none transition focus:border-blue-500 focus:ring-2 focus:ring-blue-500/20 dark:border-slate-700 dark:bg-slate-900 dark:text-white dark:placeholder-slate-400">
      </label>
      <label class="block sm:w-64">
        <span class="mb-1.5 block text-sm font-medium text-slate-700 dark:text-slate-200">
          Platform </span>
        <select id="platform" v-model="search.platform"
          class="w-full rounded-lg border border-slate-300 bg-white px-3 py-2.5 text-sm text-slate-900 outline-none transition focus:border-blue-500 focus:ring-2 focus:ring-blue-500/20 dark:border-slate-700 dark:bg-slate-900 dark:text-white">
          <option value="">All platforms</option>
          <option v-for="platform in platforms" :key="platform" :value="platform">
            {{ platform }}
          </option>
        </select>
      </label>
    </form>

    <Info v-if="loading" :important="false">Page loading...</Info>
    <Info v-else-if="filteredGames.length === 0" :important="true">No game found.</Info>
    <div v-else class="games grid gap-4 grid-cols-1 md:grid-cols-2 xl:grid-cols-4">
      <GameCard v-for="game in filteredGames" :key="game.id" :game="game" />
    </div>
  </BaseLayout>
</template>

<route lang="yaml">
name: home
meta:
  title: Home
</route>
