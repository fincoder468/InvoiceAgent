import axios from 'axios'

const BASE = 'http://localhost:5031/invoice'

export const uploadInvoice  = (formData) => axios.post(`${BASE}/upload`, formData)
export const reconcile      = (id)       => axios.post(`${BASE}/reconcile/${id}`)
export const getReport      = (id)       => axios.get(`${BASE}/report/${id}`)
export const getAllInvoices  = ()         => axios.get(`${BASE}/all`)