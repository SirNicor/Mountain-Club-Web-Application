<script setup lang="ts">
import { computed, useId } from 'vue'
const props = withDefaults(defineProps<{ variant?: string; seed?: number }>(), { variant: 'karelia', seed: 1 })
const uid = useId()
const rnd = (n: number) => {
  let t = (props.seed * 374761393 + n * 668265263) >>> 0
  t = Math.imul(t ^ (t >>> 13), 1274126177) >>> 0
  return ((t ^ (t >>> 16)) >>> 0) / 4294967295
}
const palettes: Record<string, [string, string, string, string, string]> = {
  karelia: ['#0F2B21', '#1D5C3F', '#2E7D5B', '#7FB69A', '#E9F1F5'],
  forest: ['#123B2C', '#1D5C3F', '#2E7D32', '#6FA07C', '#E8EFE7'],
  cliff: ['#2B2118', '#6B4A2F', '#C65D3A', '#E0A458', '#EDE8DE'],
  ridge: ['#12233B', '#1E3A8A', '#4A6FB5', '#9DB8E0', '#E9F1F5'],
  map: ['#F8F7F4', '#E8EFE7', '#1D5C3F', '#C65D3A', '#1F2937'],
  lake: ['#0F2B21', '#1D5C3F', '#3E8E7E', '#9CC5B8', '#E9F1F5'],
  backpack: ['#EDE8DE', '#D8CDBB', '#1D5C3F', '#C65D3A', '#1F2937'],
  team: ['#0F2B21', '#1D5C3F', '#2E7D5B', '#C9D6CC', '#E9F1F5']
}
const pal = computed(() => palettes[props.variant] ?? palettes.karelia)
const ridge = (layer: number, base: number, amp: number) => {
  const pts: string[] = ['0,500', `0,${base}`]
  const n = 7
  for (let i = 0; i <= n; i++) {
    const x = (800 / n) * i
    const y = base - amp * (0.35 + rnd(layer * 31 + i) * 0.65) * (i % 2 === 0 ? 1 : 0.55)
    pts.push(`${x.toFixed(0)},${y.toFixed(0)}`)
  }
  pts.push('800,500')
  return pts.join(' ')
}
const ridges = computed(() => [
  { points: ridge(1, 300, 150), fill: pal.value[1], opacity: 0.55 },
  { points: ridge(2, 360, 130), fill: pal.value[2], opacity: 0.75 },
  { points: ridge(3, 420, 110), fill: pal.value[0], opacity: 1 }
])
const pines = computed(() => Array.from({ length: 14 }, (_, i) => ({
  x: 20 + rnd(60 + i) * 760,
  y: 400 + rnd(90 + i) * 70,
  s: 0.6 + rnd(120 + i) * 0.9
})))
const contours = computed(() => Array.from({ length: 6 }, (_, i) => ({
  cx: 400 + (rnd(200 + i) - 0.5) * 160,
  cy: 250 + (rnd(230 + i) - 0.5) * 120,
  rx: 90 + i * 52,
  ry: 60 + i * 34
})))
const isMap = computed(() => props.variant === 'map')
const isCliff = computed(() => props.variant === 'cliff')
const isPack = computed(() => props.variant === 'backpack')
const isTeam = computed(() => props.variant === 'team')
const hasWater = computed(() => ['karelia', 'lake'].includes(props.variant))
const hasPines = computed(() => ['karelia', 'forest', 'lake', 'team'].includes(props.variant))
const hasSnow = computed(() => props.variant === 'ridge')
</script>
<template>
  <svg viewBox="0 0 800 500" preserveAspectRatio="xMidYMid slice" class="block h-full w-full" aria-hidden="true">
    <defs>
      <linearGradient :id="`${uid}-sky`" x1="0" y1="0" x2="0" y2="1">
        <stop offset="0" :stop-color="pal[4]" />
        <stop offset="1" :stop-color="pal[3]" />
      </linearGradient>
      <linearGradient :id="`${uid}-water`" x1="0" y1="0" x2="0" y2="1">
        <stop offset="0" :stop-color="pal[3]" />
        <stop offset="1" :stop-color="pal[1]" />
      </linearGradient>
      <filter :id="`${uid}-grain`">
        <feTurbulence type="fractalNoise" baseFrequency="0.8" numOctaves="2" stitchTiles="stitch" />
        <feColorMatrix type="matrix" values="0 0 0 0 0  0 0 0 0 0  0 0 0 0 0  0 0 0 0.5 0" />
      </filter>
    </defs>
    <rect width="800" height="500" :fill="`url(#${uid}-sky)`" />
    <circle v-if="!isMap && !isPack" cx="620" cy="120" r="46" :fill="pal[4]" opacity="0.9" />
    <template v-if="isMap">
      <ellipse v-for="(c, i) in contours" :key="i" :cx="c.cx" :cy="c.cy" :rx="c.rx" :ry="c.ry" fill="none" :stroke="pal[2]" stroke-width="1.5" :opacity="0.5 - i * 0.06" />
      <path d="M120 400 C 240 330, 300 360, 400 280 S 600 180, 690 130" fill="none" :stroke="pal[3]" stroke-width="4" stroke-dasharray="10 10" stroke-linecap="round" />
      <circle cx="120" cy="400" r="9" :fill="pal[3]" />
      <circle cx="690" cy="130" r="9" :fill="pal[2]" />
      <g :stroke="pal[4]" stroke-width="3" fill="none" opacity="0.9">
        <circle cx="660" cy="380" r="34" />
        <path d="M660 352 L668 380 L660 408 L652 380 Z" :fill="pal[4]" stroke="none" />
      </g>
    </template>
    <template v-else-if="isCliff">
      <polygon points="180,500 260,60 420,40 520,500" :fill="pal[1]" />
      <polygon points="420,40 560,90 640,500 520,500" :fill="pal[2]" opacity="0.85" />
      <g :stroke="pal[0]" stroke-width="3" opacity="0.35">
        <path d="M300 120 L330 470" /><path d="M380 90 L400 480" /><path d="M470 110 L500 470" />
      </g>
      <path d="M340 60 C 350 180, 330 260, 360 380" fill="none" :stroke="pal[3]" stroke-width="4" stroke-linecap="round" />
      <circle cx="352" cy="250" r="10" :fill="pal[3]" />
      <path d="M352 260 l-8 26 M352 260 l10 24 M352 268 l-14 12 M352 268 l16 10" :stroke="pal[3]" stroke-width="5" stroke-linecap="round" />
    </template>
    <template v-else-if="isPack">
      <rect x="0" y="380" width="800" height="120" :fill="pal[1]" opacity="0.5" />
      <rect x="300" y="180" width="200" height="230" rx="46" :fill="pal[2]" />
      <rect x="330" y="150" width="140" height="70" rx="30" :fill="pal[2]" />
      <rect x="330" y="270" width="140" height="100" rx="24" :fill="pal[3]" />
      <path d="M300 240 q-40 20 -36 90 M500 240 q40 20 36 90" fill="none" :stroke="pal[0]" stroke-width="14" stroke-linecap="round" opacity="0.7" />
      <rect x="360" y="300" width="80" height="14" rx="7" :fill="pal[4]" opacity="0.8" />
    </template>
    <template v-else>
      <polygon v-for="(r, i) in ridges" :key="i" :points="r.points" :fill="r.fill" :opacity="r.opacity" />
      <template v-if="hasSnow">
        <polygon points="240,180 280,150 320,185 300,178 280,190 260,176" :fill="pal[4]" opacity="0.95" />
        <polygon points="470,160 510,130 550,165 530,158 510,170 490,156" :fill="pal[4]" opacity="0.95" />
      </template>
      <rect v-if="hasWater" x="0" y="430" width="800" height="70" :fill="`url(#${uid}-water)`" opacity="0.9" />
      <g v-if="hasPines" :fill="pal[0]">
        <g v-for="(p, i) in pines" :key="i" :transform="`translate(${p.x} ${p.y}) scale(${p.s})`">
          <polygon points="0,-46 14,-18 6,-18 20,6 -20,6 -6,-18 -14,-18" />
          <rect x="-3" y="6" width="6" height="12" />
        </g>
      </g>
      <g v-if="isTeam" :fill="pal[4]">
        <g v-for="i in 4" :key="i" :transform="`translate(${300 + i * 60} 402)`">
          <circle cx="0" cy="-26" r="8" />
          <path d="M0 -18 q10 4 8 26 l-16 0 q-2 -22 8 -26" />
        </g>
      </g>
    </template>
    <rect width="800" height="500" :filter="`url(#${uid}-grain)`" opacity="0.05" />
  </svg>
</template>