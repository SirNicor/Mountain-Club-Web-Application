export interface TocItem {
  id: string
  text: string
  level: number
}

const ALLOWED = new Set([
  'P', 'H1', 'H2', 'H3', 'H4', 'UL', 'OL', 'LI', 'STRONG', 'EM', 'B', 'I',
  'A', 'BLOCKQUOTE', 'CODE', 'PRE', 'SPAN', 'DIV', 'BR', 'HR',
  'TABLE', 'THEAD', 'TBODY', 'TR', 'TH', 'TD'
])

export function sanitizeHtml(html: string): { html: string; toc: TocItem[] } {
  const doc = new DOMParser().parseFromString(html, 'text/html')
  const toc: TocItem[] = []
  let index = 0

  const walk = (node: Element) => {
    for (const child of Array.from(node.children)) {
      if (!ALLOWED.has(child.tagName)) {
        child.remove()
        continue
      }
      const href = child.tagName === 'A' ? child.getAttribute('href') ?? '' : ''
      for (const attr of Array.from(child.attributes).map((a) => a.name)) {
        child.removeAttribute(attr)
      }
      if (child.tagName === 'A') {
        if (/^(https?:|mailto:|#)/i.test(href)) {
          child.setAttribute('href', href)
          child.setAttribute('rel', 'noopener')
          if (/^https?:/i.test(href)) child.setAttribute('target', '_blank')
        }
      }
      if (child.tagName === 'H2' || child.tagName === 'H3') {
        const id = `sec-${index++}`
        child.setAttribute('id', id)
        toc.push({ id, text: child.textContent ?? '', level: Number(child.tagName[1]) })
      }
      walk(child)
    }
  }

  walk(doc.body)
  return { html: doc.body.innerHTML, toc }
}