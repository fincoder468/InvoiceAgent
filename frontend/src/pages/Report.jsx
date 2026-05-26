import { useEffect, useState } from 'react'
import { useParams, Link } from 'react-router-dom'
import { getReport } from '../api'
import './Report.css'

const statusColor = s => ({ MATCHED:'success', PARTIAL:'warning', FAILED:'danger', PENDING:'muted' }[s] ?? 'muted')

export default function Report() {
  const { id } = useParams()
  const [report, setReport] = useState(null)
  const [error, setError]   = useState(null)

  useEffect(() => {
    getReport(id).then(r => setReport(r.data)).catch(() => setError('Report not found'))
  }, [id])

  if (error)   return <p style={{color:'var(--danger)'}}>{error}</p>
  if (!report) return <p style={{color:'var(--muted)'}}>Loading…</p>

  const d  = report.extractedData  ?? report.ExtractedData  ?? {}
  const a  = report.anomalies      ?? report.Anomalies      ?? []
  const rs = report.reconciliationStatus ?? report.ReconciliationStatus ?? 'PENDING'

  return (
    <div className="report-page">
      <div className="report-header">
        <div>
          <span className="report-id"># {report.invoiceId ?? report.InvoiceId}</span>
          <h1 className="report-vendor">{d.vendorName ?? d.VendorName}</h1>
        </div>
        <span className={`badge badge-${statusColor(rs)}`}>{rs}</span>
      </div>

      <div className="cards">
        <div className="card">
          <h3>Extracted Data</h3>
          <dl>
            <dt>Invoice #</dt><dd>{d.invoiceNumber  ?? d.InvoiceNumber}</dd>
            <dt>Date</dt>     <dd>{d.invoiceDate    ?? d.InvoiceDate}</dd>
            <dt>PO Ref</dt>   <dd>{(d.poReference ?? d.PoReference) || '—'}</dd>
            <dt>Matched PO</dt><dd>{(report.matchedPo ?? report.MatchedPo) || '—'}</dd>
            <dt>Total</dt>    <dd>{d.currency ?? d.Currency} {(d.totalAmount ?? d.TotalAmount)?.toFixed(2)}</dd>
          </dl>
        </div>

        <div className="card">
          <h3>Line Items</h3>
          <table className="line-table">
            <thead><tr><th>Description</th><th>Qty</th><th>Unit Price</th></tr></thead>
            <tbody>
              {(d.lineItems ?? d.LineItems ?? []).map((li, i) => (
                <tr key={i}>
                  <td>{li.description ?? li.Description}</td>
                  <td>{li.qty         ?? li.Qty}</td>
                  <td>{(li.unitPrice  ?? li.UnitPrice)?.toFixed(2)}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </div>

      <div className="card anomalies">
        <h3>Anomalies {a.length > 0 && <span className="badge badge-danger">{a.length}</span>}</h3>
        {a.length === 0
          ? <p className="none">No anomalies detected ✓</p>
          : a.map((x, i) => (
            <div key={i} className="anomaly-row">
              <span className="anomaly-type">{x.type   ?? x.Type}</span>
              <span className="anomaly-detail">{x.detail ?? x.Detail}</span>
            </div>
          ))
        }
      </div>

      <Link to="/dashboard" className="back-link">← Back to Dashboard</Link>
    </div>
  )
}