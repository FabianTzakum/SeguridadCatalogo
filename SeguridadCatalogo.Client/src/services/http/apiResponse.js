export function unwrapData(response, fallback = null) {
  return response?.data?.data ?? response?.data ?? fallback
}

export function unwrapList(response, fallback = []) {
  const data = unwrapData(response, fallback)

  if (Array.isArray(data)) {
    return data
  }

  if (Array.isArray(data?.items)) {
    return data.items
  }

  if (Array.isArray(data?.data)) {
    return data.data
  }

  return fallback
}

export function getApiMessage(error, fallback = "Ocurrió un error inesperado.") {
  return (
    error?.response?.data?.message ||
    error?.response?.data?.title ||
    error?.message ||
    fallback
  )
}

export function getValidationErrors(error) {
  return error?.response?.data?.errors || {}
}
