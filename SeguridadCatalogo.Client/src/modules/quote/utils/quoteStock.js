export function getStockLabel(product = {}) {
  const stock = Number(product.stock || product.stockQuantity || 0)

  if (product.backorder) {
    return "Bajo pedido"
  }

  if (stock <= 0) {
    return "Consultar disponibilidad"
  }

  if (stock <= 5) {
    return "Pocas piezas"
  }

  return "Disponible"
}

export function isProductQuotable(product = {}) {
  return Boolean(product.id && product.name)
}

export function normalizeQuoteQuantity(value) {
  const quantity = Number(value || 1)

  if (Number.isNaN(quantity) || quantity < 1) {
    return 1
  }

  return quantity
}
