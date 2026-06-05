export const defaultPagination = {
  items: [],
  page: 1,
  pageSize: 12,
  totalItems: 0,
  totalPages: 0,
  hasPreviousPage: false,
  hasNextPage: false
}

export function normalizePagedResult(value, fallbackPageSize = 12) {
  const data = value || {}

  const items = data.items || data.data || data.results || []

  const page = Number(data.page || data.currentPage || 1)
  const pageSize = Number(data.pageSize || data.perPage || fallbackPageSize)
  const totalItems = Number(data.totalItems || data.total || items.length || 0)
  const totalPages = Number(
    data.totalPages || data.lastPage || Math.ceil(totalItems / Math.max(pageSize, 1)) || 0
  )

  return {
    items,
    page,
    pageSize,
    totalItems,
    totalPages,
    hasPreviousPage: page > 1,
    hasNextPage: totalPages > 0 ? page < totalPages : false
  }
}
