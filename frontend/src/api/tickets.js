import { mockFetch } from './mockTickets.js'
const baseUrl = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'
const useMock = import.meta.env.VITE_USE_MOCK === 'true'
async function request(path, options = {}) {
  const url = useMock ? `${baseUrl}/__mock${path}` : `${baseUrl}${path}`
  return (useMock ? mockFetch : fetch)(url, { ...options, credentials: 'include' })
}
export const getTickets = () => request('/api/cable-tickets')
export const getSites = () => request('/api/network-sites')
export const getElectricians = () => request('/api/electricians')
export const getMe = () => request('/api/auth/me')
export const login = (login, password) => request('/api/auth/login', { method:'POST', headers:{'Content-Type':'application/json'}, body:JSON.stringify({login,password}) })
export const logout = () => request('/api/auth/logout',{method:'POST'})
export const createTicket = payload => request('/api/cable-tickets',{method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify(payload)})
export const assignTicket = (id,assigneeUserId)=>request(`/api/cable-tickets/${id}/assignee`,{method:'PATCH',headers:{'Content-Type':'application/json'},body:JSON.stringify({assigneeUserId})})
export const changeTicketStatus = (id,status)=>request(`/api/cable-tickets/${id}/status`,{method:'PATCH',headers:{'Content-Type':'application/json'},body:JSON.stringify({status})})
