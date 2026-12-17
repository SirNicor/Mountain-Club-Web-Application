<script setup lang="ts">
import { computed } from 'vue'
import type { EquipmentDto } from '@/api/types'
import { formatMoney } from '@/utils/format'

const props = defineProps<{ item: EquipmentDto }>()
const free = computed(() => Math.max(0, props.item.availableCount))
const fill = computed(() => props.item.totalCount > 0
  ? Math.min(100, Math.round((free.value / props.item.totalCount) * 100))
  : 0)
</script>
<template>
  <article class="flex flex-col rounded-card border border-black/5 bg-surface p-4 shadow-sm transition-shadow hover:shadow-md">
    <div class="flex items-start justify-between gap-3">
      <h3 class="text-[17px] font-semibold leading-snug">{{ item.name }}</h3>
      <span class="shrink-0 rounded-control bg-band px-2.5 py-0.5 text-xs font-medium text-pine">{{ item.category }}</span>
    </div>
    <p class="mt-2 text-sm text-muted">{{ item.description }}</p>
    <p class="mt-3 text-sm">Состояние: <span class="font-medium">{{ item.condition }}</span></p>
    <div class="mt-auto pt-4">
      <div class="flex items-center justify-between text-xs text-muted">
        <span>{{ free }} из {{ item.totalCount }} доступно</span>
        <span class="font-medium text-pine">{{ item.rentalPricePerDay === 0 ? 'Бесплатно' : formatMoney(item.rentalPricePerDay) + ' / день' }}</span>
      </div>
      <div class="mt-2 h-1.5 overflow-hidden rounded-full bg-black/10">
        <div class="h-full rounded-full bg-pine transition-all duration-500" :style="{ width: `${fill}%` }" />
      </div>
    </div>
  </article>
</template>