function normalizeArray(value) {
  if (Array.isArray(value)) {
    return value
  }

  if (Array.isArray(value?.data)) {
    return value.data
  }

  if (Array.isArray(value?.items)) {
    return value.items
  }

  return []
}

function normalizeImage(value) {
  return (
    value?.image ||
    value?.imageUrl ||
    value?.mainImage ||
    value?.coverImage ||
    value?.url ||
    ""
  )
}

function mapCategory(item = {}) {
  return {
    id: item.id,
    name: item.name || item.title || "",
    slug: item.slug || "",
    description: item.description || "",
    icon: item.icon || "package",
    productsCount: Number(item.productsCount || item.totalProducts || item.count || 0)
  }
}

function mapBrand(item = {}) {
  return {
    id: item.id,
    name: item.name || "",
    slug: item.slug || "",
    logo: item.logo || item.logoUrl || "",
    productsCount: Number(item.productsCount || item.totalProducts || item.count || 0)
  }
}

function mapProductImage(item = {}) {
  return {
    id: item.id,
    url: normalizeImage(item),
    image: normalizeImage(item),
    alt: item.alt || item.altText || item.title || "",
    type: item.type || "image",
    sortOrder: Number(item.sortOrder || item.order || 0),
    isMain: Boolean(item.isMain || item.main)
  }
}

function mapProductDocument(item = {}) {
  return {
    id: item.id,
    title: item.title || item.name || "",
    url: item.url || item.fileUrl || item.path || "",
    type: item.type || item.fileType || "Documento",
    size: item.size || item.fileSize || ""
  }
}

function mapProductSpec(item = {}) {
  return {
    id: item.id || item.key || item.label,
    label: item.label || item.name || item.key || "",
    value: item.value || "",
    group: item.group || item.section || ""
  }
}

export function mapProduct(item = {}) {
  const category = item.category || null
  const brand = item.brand || null

  return {
    id: item.id,
    name: item.name || item.title || "",
    shortName: item.shortName || item.name || item.title || "",
    slug: item.slug || "",
    code: item.code || item.sku || item.productCode || "",
    sku: item.sku || item.code || "",
    model: item.model || item.modelName || "",
    brand: item.brandName || brand?.name || item.brand || "",
    brandName: item.brandName || brand?.name || "",
    category: item.categoryName || category?.name || item.category || "",
    categoryName: item.categoryName || category?.name || "",
    categorySlug: item.categorySlug || category?.slug || "",
    type: item.type || item.productType || "",
    shortDescription:
      item.shortDescription ||
      item.summary ||
      item.description ||
      item.name ||
      "",
    summary:
      item.summary ||
      item.shortDescription ||
      item.description ||
      "",
    description: item.description || "",
    image: normalizeImage(item),
    price: item.price ?? item.salePrice ?? item.regularPrice ?? null,
    priceLabel: item.priceLabel || "",
    warrantyMonths: Number(item.warrantyMonths || item.warranty || 0),
    stock: Number(item.stock || item.stockQuantity || 0),
    stockQuantity: Number(item.stockQuantity || item.stock || 0),
    stockStatus: item.stockStatus || item.availability || "",
    available: Boolean(item.available ?? item.isAvailable ?? true),
    backorder: Boolean(item.backorder || item.isBackorder),
    badge: item.badge || "",
    status: item.status || "published",
    featured: Boolean(item.featured),
    tags: normalizeArray(item.tags),
    features: normalizeArray(item.features),
    applications: normalizeArray(item.applications),
    includedItems: normalizeArray(item.includedItems || item.includes),
    createdAt: item.createdAt || null,
    updatedAt: item.updatedAt || null
  }
}

export function mapProductDetail(item = {}) {
  if (!item) {
    return null
  }

  const product = mapProduct(item)

  return {
    ...product,
    content: item.content || item.longDescription || item.description || "",
    technicalDescription: item.technicalDescription || "",
    gallery: normalizeArray(item.gallery || item.images).map(mapProductImage),
    images: normalizeArray(item.images || item.gallery).map(mapProductImage),
    specs: normalizeArray(item.specs || item.specifications).map(mapProductSpec),
    documents: normalizeArray(item.documents).map(mapProductDocument),
    relatedProducts: normalizeArray(item.relatedProducts).map(mapProduct),
    applications: normalizeArray(item.applications),
    includedItems: normalizeArray(item.includedItems || item.includes),
    highlights: normalizeArray(item.highlights || item.features),
    seo: item.seo || {}
  }
}

export function mapProductFilters(data = {}) {
  return {
    categories: normalizeArray(data.categories).map(mapCategory),
    brands: normalizeArray(data.brands).map(mapBrand),
    types: normalizeArray(data.types).map((item) => ({
      id: item.id || item.value || item.slug,
      label: item.label || item.name || item.title || item.value || "",
      value: item.value || item.slug || item.id || ""
    }))
  }
}
