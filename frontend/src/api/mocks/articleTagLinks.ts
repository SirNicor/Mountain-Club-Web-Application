// MOCK: удалить после готовности backend (endpoint'а связей статья-тег нет)
export const ARTICLE_TAG_LINKS: { articleId: number; tagIndexes: number[] }[] = [
  { articleId: 1, tagIndexes: [0, 1] },
  { articleId: 2, tagIndexes: [1] },
  { articleId: 3, tagIndexes: [2] },
  { articleId: 4, tagIndexes: [0] },
  { articleId: 5, tagIndexes: [1, 2] },
  { articleId: 6, tagIndexes: [0, 2] }
]