import { onBeforeUnmount, onMounted, type Ref } from 'vue'

export function useReveal(root: Ref<HTMLElement | null>) {
  let io: IntersectionObserver | null = null
  onMounted(() => {
    const el = root.value
    if (!el) return
    const targets = Array.from(el.querySelectorAll<HTMLElement>('[data-reveal]'))
    if (window.matchMedia('(prefers-reduced-motion: reduce)').matches || !('IntersectionObserver' in window)) {
      targets.forEach((t) => t.classList.add('is-visible'))
      return
    }
    io = new IntersectionObserver((entries) => {
      for (const en of entries) {
        if (en.isIntersecting) {
          en.target.classList.add('is-visible')
          io?.unobserve(en.target)
        }
      }
    }, { threshold: 0.15, rootMargin: '0px 0px -8% 0px' })
    targets.forEach((t) => io?.observe(t))
  })
  onBeforeUnmount(() => { io?.disconnect(); io = null })
}