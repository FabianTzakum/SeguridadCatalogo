import { computed, ref } from "vue"

const STORAGE_KEY = "seguridad_catalogo_quote_cart"

const items = ref(loadItems())

function loadItems() {
  try {
    const stored = localStorage.getItem(STORAGE_KEY)

    return stored ? JSON.parse(stored) : []
  } catch {
    return []
  }
}

function persistItems() {
  localStorage.setItem(STORAGE_KEY, JSON.stringify(items.value))
}

function normalizeProduct(product = {}) {
  return {
    id: product.id,
    name: product.name || product.shortName || "",
    slug: product.slug || "",
    code: product.code || product.sku || "",
    brand: product.brand || product.brandName || "",
    model: product.model || "",
    image: product.image || "",
    quantity: Number(product.quantity || 1)
  }
}

export function useQuoteCart() {
  const count = computed(() => {
    return items.value.reduce((total, item) => total + Number(item.quantity || 1), 0)
  })

  const hasItems = computed(() => items.value.length > 0)

  function addItem(product) {
    const nextProduct = normalizeProduct(product)
    const existing = items.value.find((item) => item.id === nextProduct.id)

    if (existing) {
      existing.quantity += nextProduct.quantity
    } else {
      items.value.push(nextProduct)
    }

    persistItems()
  }

  function updateQuantity(productId, quantity) {
    const nextQuantity = Number(quantity || 1)

    items.value = items.value.map((item) => {
      if (item.id !== productId) {
        return item
      }

      return {
        ...item,
        quantity: Math.max(nextQuantity, 1)
      }
    })

    persistItems()
  }

  function removeItem(productId) {
    items.value = items.value.filter((item) => item.id !== productId)
    persistItems()
  }

  function clearCart() {
    items.value = []
    persistItems()
  }

  function isInCart(productId) {
    return items.value.some((item) => item.id === productId)
  }

  return {
    items,
    count,
    hasItems,
    addItem,
    updateQuantity,
    removeItem,
    clearCart,
    isInCart
  }
}
