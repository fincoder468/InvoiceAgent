import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { getAllInvoices } from '../api'
import './Dashboard.css'

const statusColor = s => ({ MATCHED:'success', PARTIAL:'warning', FAILED:'danger', PENDING:'muted' }[s] ?? 'muted')

export default function Dashboard() {
  const [invoices, setInvoices] = useState([])
  const [loading, setLoading]   = useState(true)

  useEffect(() => {
    getAllInvoices()
      .then(r => setInvoices(Array.from(r.data).reverse()))
      .finally(() => setLoading(false))
  }, [])

  if (loading) return <p style={{color:'var(--muted)'}}>Loading…</p>

  return (
    <div className="dashboard-page">
      <div className="dash-header">
        <h1 className="page-title">All Invoices</h1>
        <Link to="/" className="btn-outline">+ New Invoice</Link>
      </div>

      {invoices.length === 0
        ? <p className="empty">No invoices yet. <Link to="/">Upload one →</Link></p>
        : (
          <table className="inv-table">
            <thead>
              <tr>
                <th>ID</th><th>Vendor</th><th>Invoice #</th>
                <th>Amount</th><th>PO Ref</th><th>Status</th><th></th>
              </tr>
            </thead>
            <tbody>
              {invoices.map(inv => (
                <tr key={inv.InvoiceId}>
                  <td className="mono">{inv.InvoiceId}</td>
                  <td>{inv.ExtractedData.VendorName}</td>
                  <td className="mono">{inv.ExtractedData.InvoiceNumber}</td>
                  <td className="mono">{inv.ExtractedData.Currency} {inv.ExtractedData.TotalAmount?.toFixed(2)}</td>
                  <td className="mono">{inv.ExtractedData.PoReference || '—'}</td>
                  <td><span className={`badge badge-${statusColor(inv.ReconciliationStatus)}`}>{inv.ReconciliationStatus}</span></td>
                  <td><Link to={`/report/${inv.InvoiceId}`} className="view-link">View →</Link></td>
                </tr>
              ))}
            </tbody>
          </table>
        )
      }
    </div>
  )
}