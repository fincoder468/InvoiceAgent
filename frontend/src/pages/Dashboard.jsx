import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { getAllInvoices } from '../api'
import './Dashboard.css'

const statusColor = s => ({ MATCHED:'success', PARTIAL:'warning', FAILED:'danger', PENDING:'muted' }[s] ?? 'muted')

export default function Dashboard() {
  const [invoices, setInvoices] = useState([])
  const [loading, setLoading]   = useState(true)
  const [error, setError]       = useState(null)

  useEffect(() => {
    getAllInvoices()
      .then(r => {
        const data = Array.isArray(r.data) ? r.data : Object.values(r.data)
        setInvoices(data.reverse())
      })
      .catch(err => setError(err.message))
      .finally(() => setLoading(false))
  }, [])

  if (loading) return <p style={{color:'var(--muted)', padding:'2rem'}}>Loading…</p>
  if (error)   return <p style={{color:'var(--danger)', padding:'2rem'}}>Error: {error}</p>

  const getName  = inv => inv.extractedData?.vendorName    ?? inv.ExtractedData?.VendorName    ?? '—'
  const getNum   = inv => inv.extractedData?.invoiceNumber ?? inv.ExtractedData?.InvoiceNumber ?? '—'
  const getAmt   = inv => inv.extractedData?.totalAmount   ?? inv.ExtractedData?.TotalAmount   ?? 0
  const getCur   = inv => inv.extractedData?.currency      ?? inv.ExtractedData?.Currency      ?? ''
  const getPo    = inv => inv.extractedData?.poReference   ?? inv.ExtractedData?.PoReference   ?? '—'
  const getStatus= inv => inv.reconciliationStatus ?? inv.ReconciliationStatus ?? 'PENDING'
  const getId    = inv => inv.invoiceId ?? inv.InvoiceId ?? ''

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
              {invoices.map((inv, i) => (
                <tr key={getId(inv) || i}>
                  <td className="mono">{getId(inv)}</td>
                  <td>{getName(inv)}</td>
                  <td className="mono">{getNum(inv)}</td>
                  <td className="mono">{getCur(inv)} {Number(getAmt(inv)).toFixed(2)}</td>
                  <td className="mono">{getPo(inv)}</td>
                  <td><span className={`badge badge-${statusColor(getStatus(inv))}`}>{getStatus(inv)}</span></td>
                  <td><Link to={`/report/${getId(inv)}`} className="view-link">View →</Link></td>
                </tr>
              ))}
            </tbody>
          </table>
        )
      }
    </div>
  )
}