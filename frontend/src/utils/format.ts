const df = new Intl.DateTimeFormat('ru-RU', { dateStyle: 'medium' })
const dtf = new Intl.DateTimeFormat('ru-RU', { dateStyle: 'medium', timeStyle: 'short' })
const mf = new Intl.NumberFormat('ru-RU', { style: 'currency', currency: 'RUB', maximumFractionDigits: 0 })
export const formatDate = (iso: string) => df.format(new Date(iso))
export const formatDateTime = (iso: string) => dtf.format(new Date(iso))
export const formatMoney = (rub: number) => mf.format(rub)
export const pluralRu = (n: number, one: string, few: string, many: string) => {
  const abs = Math.abs(n) % 100
  const last = abs % 10
  if (abs > 10 && abs < 20) return many
  if (last === 1) return one
  if (last >= 2 && last <= 4) return few
  return many
}
export const daysBetweenInclusive = (fromIso: string, toIso: string) => {
  const from = new Date(fromIso)
  const to = new Date(toIso)
  const ms = Date.UTC(to.getFullYear(), to.getMonth(), to.getDate())
    - Date.UTC(from.getFullYear(), from.getMonth(), from.getDate())
  return Math.max(1, Math.round(ms / 86400000) + 1)
}

const SLUG_MAP: Record<string, string> = {
  а: 'a', б: 'b', в: 'v', г: 'g', д: 'd', е: 'e', ё: 'e', ж: 'zh', з: 'z', и: 'i', й: 'y',
  к: 'k', л: 'l', м: 'm', н: 'n', о: 'o', п: 'p', р: 'r', с: 's', т: 't', у: 'u', ф: 'f',
  х: 'h', ц: 'c', ч: 'ch', ш: 'sh', щ: 'sch', ъ: '', ы: 'y', ь: '', э: 'e', ю: 'yu', я: 'ya'
}
export function slugify(value: string): string {
  return value.toLowerCase().split('').map((ch) => (SLUG_MAP[ch] !== undefined ? SLUG_MAP[ch] : ch)).join('')
    .replace(/[^a-z0-9]+/g, '-').replace(/^-+|-+$/g, '').slice(0, 80)
}