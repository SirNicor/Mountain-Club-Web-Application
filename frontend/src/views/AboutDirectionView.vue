<script setup lang="ts">
import { computed } from "vue"
import { RouterLink, useRoute } from "vue-router"
import EmptyState from "@/components/ui/EmptyState.vue"

const route = useRoute()
const code = computed(() => route.params.direction as string)
const names: Record<string, string> = {
  RockClimbing: "Скалолазание",
  Hiking: "Пеший туризм",
  Mountaineering: "Альпинизм",
  Orienteering: "Ориентирование"
}
const title = computed(() => names[code.value] ?? "Направление")
</script>
<template>
  <div class="mx-auto max-w-6xl px-6 pt-10 pb-16">
    <nav aria-label="Хлебные крошки" class="text-sm text-muted">
      <RouterLink to="/" class="hover:text-pine">Главная</RouterLink>
      <span aria-hidden="true"> / </span>
      <RouterLink to="/about" class="hover:text-pine">О клубе</RouterLink>
      <span aria-hidden="true"> / </span>
      <span class="text-text">{{ title }}</span>
    </nav>
    <h1 class="mt-6">{{ title }}</h1>
    <div class="mt-10">
      <EmptyState title="Здесь будет описание направления" text="Мы ещё готовим материалы — скоро расскажем про маршруты, снаряжение и тренировки." />
    </div>
  </div>
</template>