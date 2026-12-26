const API_URL = (import.meta.env.VITE_API_URL || 'https://localhost:7046').replace(/\/$/, '')

async function request(path, options = {}, retry = true) {
  let response
  try {
    response = await fetch(`${API_URL}${path}`, {
      ...options,
      credentials: 'include',
      headers: { 'Content-Type': 'application/json', ...options.headers },
    })
  } catch {
    throw new Error(`Could not reach the API at ${API_URL}. Start the ASP.NET backend and check its HTTPS certificate.`)
  }

  if (response.status === 401 && retry && !path.includes('/Auth/login') && !path.includes('/Auth/refresh-token')) {
    const refreshed = await request('/api/Auth/refresh-token', { method: 'POST' }, false).catch(() => null)
    if (refreshed) return request(path, options, false)
  }

  const body = response.status === 204 ? null : await response.json().catch(() => null)
  if (!response.ok || body?.success === false) {
    const message = body?.errors?.join(' ') || body?.message || `Request failed (${response.status}).`
    const error = new Error(message)
    error.status = response.status
    throw error
  }
  return body?.data ?? body
}

export const api = {
  login: (data) => request('/api/Auth/login', { method: 'POST', body: JSON.stringify(data) }, false),
  register: (data) => request('/api/Auth/register', { method: 'POST', body: JSON.stringify(data) }, false),
  sendOtp: (email) => request('/api/EmailOtp/send', { method: 'POST', body: JSON.stringify({ email }) }, false),
  students: () => request('/api/Student/getall'),
  createStudent: (data) => request('/api/Student/create', { method: 'POST', body: JSON.stringify(data) }),
  updateStudent: (id, data) => request(`/api/Student/update/${id}`, { method: 'PUT', body: JSON.stringify(data) }),
  deleteStudent: (id) => request(`/api/Student/delete/${id}`, { method: 'DELETE' }),
  logout: () => request('/api/Auth/logout', { method: 'POST' }, false),
}
