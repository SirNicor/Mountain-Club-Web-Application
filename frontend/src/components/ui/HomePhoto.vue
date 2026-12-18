<script setup lang="ts">
import { computed, ref } from 'vue'

const props = defineProps<{ name: string; alt?: string; imgClass?: string; eager?: boolean }>()

const EXTS = ['jpg', 'jpeg', 'png', 'webp']
const idx = ref(0)
const failed = ref(false)
const current = computed(() => (failed.value ? null : `/home/${props.name}.${EXTS[idx.value]}`))

function advance() {
  if (idx.value < EXTS.length - 1) idx.value += 1
  else failed.value = true
}
</script>
<template>
  <img v-if="current" :src="current" :alt="alt ?? name" :class="imgClass" :loading="eager ? 'eager' : 'lazy'" @error="advance" />
  <slot v-else></slot>
  <slot v-if="current" name="overlay"></slot>
</template>