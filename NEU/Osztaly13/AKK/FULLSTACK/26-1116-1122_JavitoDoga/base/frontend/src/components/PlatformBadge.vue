<script setup>
import { computed } from 'vue'

const props = defineProps({
  platform: {
    type: String,
    required: true
  }
})

const platformClasses = {
  'Game Boy Color': 'bg-red-600 text-white',
  'MS-DOS': 'bg-sky-600 text-white',
  'PlayStation': 'bg-blue-600 text-white',
  'Windows': 'bg-sky-600 text-white',
  'Dreamcast': 'bg-violet-600 text-white',
  'Android': 'bg-emerald-600 text-white',
  'iOS': 'bg-emerald-600 text-white',
  'macOS': 'bg-slate-700 text-white',
  'PlayStation 2': 'bg-blue-600 text-white',
  'PlayStation 3': 'bg-blue-600 text-white',
  'PlayStation 4': 'bg-blue-600 text-white',
  'Xbox': 'bg-green-600 text-white',
  'Xbox 360': 'bg-green-600 text-white',
  'PlayStation 5': 'bg-blue-600 text-white',
  'Xbox One': 'bg-green-600 text-white',
  'Xbox Series X/S': 'bg-green-600 text-white',
  'Nintendo DS': 'bg-red-600 text-white',
  'PlayStation Portable': 'bg-blue-600 text-white',
  'PlayStation Vita': 'bg-blue-600 text-white',
  'Linux': 'bg-orange-600 text-white',
  'Nintendo Switch': 'bg-red-600 text-white',
  'Meta Quest 2': 'bg-fuchsia-600 text-white',
  'Meta Quest 3': 'bg-fuchsia-600 text-white',
  'PlayStation VR2': 'bg-blue-600 text-white',
  'Windows VR': 'bg-fuchsia-600 text-white'
}

const defaultClasses = 'inline-flex w-fit items-center rounded-full px-2.5 py-1 text-xs font-semibold'

const classes = computed(() => {
  return `${platformClasses[props.platform] ?? ''} ${defaultClasses}`
})
</script>

<template>
  <span :class="classes">{{ platform }}</span>
</template>
