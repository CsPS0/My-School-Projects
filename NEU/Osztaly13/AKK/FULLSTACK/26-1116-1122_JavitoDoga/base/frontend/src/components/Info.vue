<script setup>
import { computed } from 'vue'

const props = defineProps({
  important: {
    type: Boolean,
    required: true
  }
})

const classes = computed(() => {
  const base = 'bg-sky-200 border border-blue-700 text-blue-700 p-4'
  return props.important ? `${base} font-bold` : base
})
</script>

<template>
  <div :class="classes">
    <slot />
  </div>
</template>
