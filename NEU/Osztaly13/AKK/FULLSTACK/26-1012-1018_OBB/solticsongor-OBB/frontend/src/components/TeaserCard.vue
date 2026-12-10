<script setup>
import Card from '@components/Card.vue'

defineProps({
  teaser: {
    type: Object,
    required: true,
  },
})
</script>

<template>
  <Card :image="teaser.image_url" :alt="teaser.title">
    <h3 class="text-lg mb-2">{{ teaser.title }}</h3>
    <p class="font-light text-sm text-ellipsis overflow-hidden whitespace-nowrap">
      {{ teaser.description }}
    </p>
  </Card>
</template>
