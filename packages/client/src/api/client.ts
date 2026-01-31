const TOKEN_KEY = 'netnotes_token'
const EMAIL_KEY = 'netnotes_email'

export const getApiBaseUrl = () => import.meta.env.VITE_API_BASE_URL ?? ''

export const getStoredToken = () => localStorage.getItem(TOKEN_KEY) ?? ''
export const setStoredToken = (token: string) => {
  localStorage.setItem(TOKEN_KEY, token)
}
export const clearStoredToken = () => {
  localStorage.removeItem(TOKEN_KEY)
}

export const getStoredEmail = () => localStorage.getItem(EMAIL_KEY) ?? ''
export const setStoredEmail = (email: string) => {
  localStorage.setItem(EMAIL_KEY, email)
}
export const clearStoredEmail = () => {
  localStorage.removeItem(EMAIL_KEY)
}

export type ApiError = {
  message: string
  status?: number
}

const buildHeaders = (token?: string, hasBody?: boolean) => {
  const headers: Record<string, string> = {}
  if (hasBody) {
    headers['Content-Type'] = 'application/json'
  }
  if (token) {
    headers.Authorization = `Bearer ${token}`
  }
  return headers
}

export const apiFetch = async <T>(
  path: string,
  options: RequestInit & { token?: string } = {},
): Promise<T> => {
  const baseUrl = getApiBaseUrl()
  if (!baseUrl) {
    throw { message: 'VITE_API_BASE_URL is not configured.' } satisfies ApiError
  }

  const { token, body, ...rest } = options
  const response = await fetch(`${baseUrl}${path}`, {
    ...rest,
    headers: {
      ...buildHeaders(token, Boolean(body)),
      ...(rest.headers ?? {}),
    },
    body,
  })

  if (!response.ok) {
    let message = 'Request failed.'
    try {
      const data = (await response.json()) as {
        message?: string
        title?: string
        detail?: string
        errors?: Record<string, string[]>
      }
      if (data?.errors) {
        const messages = Object.values(data.errors).flat()
        if (messages.length > 0) {
          message = messages.join(' ')
        }
      } else if (data?.message) {
        message = data.message
      } else if (data?.detail) {
        message = data.detail
      } else if (data?.title) {
        message = data.title
      }
    } catch {
      // ignore JSON errors
    }
    throw { message, status: response.status } satisfies ApiError
  }

  if (response.status === 204) {
    return undefined as T
  }

  return (await response.json()) as T
}
