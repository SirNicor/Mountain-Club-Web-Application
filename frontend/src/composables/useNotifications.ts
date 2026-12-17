import { computed, ref } from 'vue'
import { notificationsApi } from '@/api/notifications'
import type { NotificationDto } from '@/api/types'

export function useNotifications() {
  const items = ref<NotificationDto[] | null>(null)
  const failed = ref(false)
  const unread = ref(0)
  const unreadOnly = ref(false)

  async function load() {
    failed.value = false
    items.value = null
    try {
      const { data } = await notificationsApi.list({ pageSize: 50 })
      items.value = data.items
    } catch {
      failed.value = true
    }
  }

  async function loadUnread() {
    try {
      const { data } = await notificationsApi.unreadCount()
      unread.value = data.count
    } catch {
      unread.value = 0
    }
  }

  const visible = computed(() =>
    (items.value ?? []).filter((n) => (unreadOnly.value ? !n.isRead : true)))

  async function markRead(id: number) {
    await notificationsApi.read(id)
    if (items.value) items.value = items.value.map((n) => (n.id === id ? { ...n, isRead: true } : n))
    await loadUnread()
  }

  async function markAll() {
    await notificationsApi.readAll()
    if (items.value) items.value = items.value.map((n) => ({ ...n, isRead: true }))
    await loadUnread()
  }

  return { items, visible, failed, unread, unreadOnly, load, loadUnread, markRead, markAll }
}