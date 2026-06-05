import { computed, h, reactive, ref } from "vue"
import { RouterLink } from "vue-router"

function isExternalUrl(value) {
  return /^https?:\/\//i.test(String(value || ""))
}

function normalizeUrl(value) {
  if (!value) {
    return "/"
  }

  if (typeof value === "object") {
    return value
  }

  return String(value)
}

function navigateTo(url, options = {}) {
  const target = normalizeUrl(url)

  if (typeof target === "object") {
    window.dispatchEvent(
      new CustomEvent("seguridadcatalogo:navigate", {
        detail: {
          target,
          options
        }
      })
    )

    return
  }

  if (isExternalUrl(target)) {
    window.location.href = target
    return
  }

  window.history.pushState({}, "", target)
  window.dispatchEvent(new PopStateEvent("popstate"))

  if (!options.preserveScroll) {
    window.scrollTo({
      top: 0,
      behavior: "smooth"
    })
  }
}

export const Link = {
  name: "InertiaLinkShim",
  props: {
    href: {
      type: [String, Object],
      default: ""
    },
    to: {
      type: [String, Object],
      default: ""
    },
    method: {
      type: String,
      default: "get"
    },
    as: {
      type: String,
      default: ""
    },
    preserveScroll: {
      type: Boolean,
      default: false
    },
    preserveState: {
      type: Boolean,
      default: false
    },
    replace: {
      type: Boolean,
      default: false
    },
    data: {
      type: Object,
      default: () => ({})
    }
  },
  setup(props, { slots, attrs }) {
    const target = computed(() => props.to || props.href || "/")

    return () => {
      const tag = props.as || "a"

      if (props.method && props.method.toLowerCase() !== "get") {
        return h(
          tag === "a" ? "button" : tag,
          {
            ...attrs,
            type: tag === "button" || tag === "a" ? "button" : attrs.type,
            onClick: (event) => {
              event.preventDefault()
              navigateTo(target.value, {
                preserveScroll: props.preserveScroll,
                preserveState: props.preserveState,
                replace: props.replace,
                data: props.data,
                method: props.method
              })
            }
          },
          slots.default?.()
        )
      }

      if (typeof target.value === "string" && isExternalUrl(target.value)) {
        return h(
          "a",
          {
            ...attrs,
            href: target.value,
            target: attrs.target || "_blank",
            rel: attrs.rel || "noopener noreferrer"
          },
          slots.default?.()
        )
      }

      return h(
        RouterLink,
        {
          ...attrs,
          to: target.value
        },
        slots.default
      )
    }
  }
}

export const Head = {
  name: "InertiaHeadShim",
  setup(_, { slots }) {
    return () => h("template", null, slots.default?.())
  }
}

const pageState = reactive({
  props: {
    auth: {
      user: null
    },
    flash: {
      success: "",
      error: "",
      message: ""
    },
    errors: {}
  },
  url: typeof window !== "undefined" ? window.location.pathname : "/",
  component: ""
})

export function usePage() {
  return pageState
}

function createVisitOptions(options = {}) {
  return {
    preserveScroll: Boolean(options.preserveScroll),
    preserveState: Boolean(options.preserveState),
    replace: Boolean(options.replace),
    only: options.only || [],
    except: options.except || [],
    data: options.data || {}
  }
}

export const router = {
  visit(url, options = {}) {
    navigateTo(url, createVisitOptions(options))
  },

  get(url, data = {}, options = {}) {
    const searchParams = new URLSearchParams(data)
    const query = searchParams.toString()
    const target = query ? `${url}?${query}` : url

    navigateTo(target, createVisitOptions(options))
  },

  post(url, data = {}, options = {}) {
    return submitWithFetch("POST", url, data, options)
  },

  put(url, data = {}, options = {}) {
    return submitWithFetch("PUT", url, data, options)
  },

  patch(url, data = {}, options = {}) {
    return submitWithFetch("PATCH", url, data, options)
  },

  delete(url, options = {}) {
    return submitWithFetch("DELETE", url, {}, options)
  },

  reload(options = {}) {
    navigateTo(window.location.pathname + window.location.search, {
      preserveScroll: true,
      ...createVisitOptions(options)
    })
  }
}

async function submitWithFetch(method, url, data = {}, options = {}) {
  const nextOptions = createVisitOptions(options)

  try {
    options.onStart?.()

    const response = await fetch(url, {
      method,
      headers: {
        "Content-Type": "application/json",
        Accept: "application/json"
      },
      body: method === "GET" ? undefined : JSON.stringify(data)
    })

    const payload = await response
      .json()
      .catch(() => null)

    if (!response.ok) {
      options.onError?.(payload?.errors || payload || {})
      return payload
    }

    options.onSuccess?.(payload)
    return payload
  } catch (error) {
    options.onError?.(error)
    return null
  } finally {
    options.onFinish?.()
  }
}

export function useForm(initialData = {}) {
  const defaults = structuredClone(initialData)

  const form = reactive({
    ...structuredClone(initialData),
    errors: {},
    processing: false,
    recentlySuccessful: false,
    wasSuccessful: false,

    data() {
      return Object.keys(defaults).reduce((payload, key) => {
        payload[key] = form[key]
        return payload
      }, {})
    },

    reset(...fields) {
      if (!fields.length) {
        Object.keys(defaults).forEach((key) => {
          form[key] = defaults[key]
        })

        return
      }

      fields.forEach((field) => {
        form[field] = defaults[field]
      })
    },

    clearErrors(...fields) {
      if (!fields.length) {
        form.errors = {}
        return
      }

      fields.forEach((field) => {
        delete form.errors[field]
      })
    },

    setError(field, message) {
      form.errors[field] = message
    },

    transform(callback) {
      form.__transform = callback
      return form
    },

    async submit(method, url, options = {}) {
      form.processing = true
      form.recentlySuccessful = false
      form.wasSuccessful = false

      const rawData = form.data()
      const payload = typeof form.__transform === "function" ? form.__transform(rawData) : rawData

      try {
        options.onStart?.()

        const response = await fetch(url, {
          method: method.toUpperCase(),
          headers: {
            "Content-Type": "application/json",
            Accept: "application/json"
          },
          body: method.toLowerCase() === "get" ? undefined : JSON.stringify(payload)
        })

        const result = await response
          .json()
          .catch(() => null)

        if (!response.ok) {
          form.errors = result?.errors || {}
          options.onError?.(form.errors)
          return result
        }

        form.errors = {}
        form.wasSuccessful = true
        form.recentlySuccessful = true

        options.onSuccess?.(result)

        setTimeout(() => {
          form.recentlySuccessful = false
        }, 2000)

        return result
      } catch (error) {
        form.errors = {
          general: "No se pudo procesar la solicitud."
        }

        options.onError?.(error)

        return null
      } finally {
        form.processing = false
        options.onFinish?.()
      }
    },

    get(url, options = {}) {
      return form.submit("get", url, options)
    },

    post(url, options = {}) {
      return form.submit("post", url, options)
    },

    put(url, options = {}) {
      return form.submit("put", url, options)
    },

    patch(url, options = {}) {
      return form.submit("patch", url, options)
    },

    delete(url, options = {}) {
      return form.submit("delete", url, options)
    }
  })

  return form
}

export function deferredProps(value) {
  return value
}

export function WhenVisible(_, { slots }) {
  return slots.default?.()
}

export const Deferred = {
  name: "InertiaDeferredShim",
  setup(_, { slots }) {
    return () => slots.default?.()
  }
}

export const useRemember = (value) => ref(value)
