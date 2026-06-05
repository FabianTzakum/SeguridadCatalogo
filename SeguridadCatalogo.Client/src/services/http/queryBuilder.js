export function buildCleanParams(params = {}) {
  return Object.entries(params).reduce((accumulator, [key, value]) => {
    if (value === null || value === undefined || value === "") {
      return accumulator
    }

    if (Array.isArray(value) && value.length === 0) {
      return accumulator
    }

    accumulator[key] = value

    return accumulator
  }, {})
}

export function buildSearchParams(params = {}) {
  const searchParams = new URLSearchParams()

  Object.entries(buildCleanParams(params)).forEach(([key, value]) => {
    if (Array.isArray(value)) {
      value.forEach((item) => {
        searchParams.append(key, item)
      })

      return
    }

    searchParams.set(key, value)
  })

  return searchParams
}
