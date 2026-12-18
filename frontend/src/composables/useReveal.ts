import { onBeforeUnmount, onMounted, type Ref } from 'vue'

export function useReveal(root: Ref<HTMLElement | null>) {
  let io: IntersectionObserver | null = null
  let mo: MutationObserver | null = null
  const seen = new WeakSet<Element>()

  const mark = (el: Element) => el.classList.add('is-visible')

  function observe(el: Element) {
    if (seen.has(el)) return
    seen.add(el)
    if (io) io.observe(el)
    else mark(el)
  }

  function scan(scope: ParentNode) {
    scope.querySelectorAll('[data-reveal]').forEach(observe)
  }

  onMounted(() => {
    const el = root.value
    if (!el) return
    if (window.matchMedia('(prefers-reduced-motion: reduce)').matches || !('IntersectionObserver' in window)) {
      scan(el)
      mo = new MutationObserver((muts) => {
        for (const m of muts) m.addedNodes.forEach((n) => {
          if (!(n instanceof HTMLElement)) return
          if (n.hasAttribute('data-reveal')) mark(n)
          n.querySelectorAll('[data-reveal]').forEach(mark)
        })
      })
      mo.observe(el, { childList: true, subtree: true })
      return
    }
    io = new IntersectionObserver((entries) => {
      for (const en of entries) {
        if (en.isIntersecting) {
          mark(en.target)
          io?.unobserve(en.target)
        }
      }
    }, { threshold: 0.12, rootMargin: '0px 0px -6% 0px' })
    scan(el)
    mo = new MutationObserver((muts) => {
      for (const m of muts) m.addedNodes.forEach((n) => {
        if (!(n instanceof HTMLElement)) return
        if (n.hasAttribute('data-reveal')) observe(n)
        scan(n)
      })
    })
    mo.observe(el, { childList: true, subtree: true })
  })

  onBeforeUnmount(() => {
    io?.disconnect()
    mo?.disconnect()
    io = null
    mo = null
  })
}