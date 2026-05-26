import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { uploadInvoice, reconcile } from '../api'
import './Upload.css'

export default function Upload() {
  const [text, setText]     = useState('')
  const [file, setFile]     = useState(null)
  const [loading, setLoading] = useState(false)
  const [error, setError]   = useState(null)
  const nav = useNavigate()

  const submit = async (e) => {
    e.preventDefault()
    setError(null)
    setLoading(true)
    try {
      const fd = new FormData()
      if (file) fd.append('file', file)
      else       fd.append('rawText', text)

      const { data } = await uploadInvoice(fd)
      const id = data.invoice_id
      await reconcile(id)
      nav(`/report/${id}`)
    } catch (err) {
      const msg = err.response?.data?.errors
        ? err.response.data.errors.join(', ')
        : err.response?.data?.error ?? err.message
      setError(msg)
    } finally {
      setLoading(false)
    }
  }

  return (
    <div className="upload-page">
      <h1 className="page-title">Process Invoice</h1>
      <p className="page-sub">Upload a file or paste raw invoice text. The agent extracts, validates, and reconciles automatically.</p>

      <form className="upload-form" onSubmit={submit}>
        <div className="tabs">
          <button type="button" className={!file ? 'tab active' : 'tab'} onClick={() => setFile(null)}>Paste Text</button>
          <button type="button" className={file  ? 'tab active' : 'tab'} onClick={() => {}}>Upload File</button>
        </div>

        {!file ? (
          <textarea
            className="invoice-input"
            placeholder={`INVOICE\nVendor: TechSupply Co.\nInvoice #: INV-2026-001\nDate: 2026-04-01\nPO Reference: PO-1001\n\nItem           Qty   Unit Price\nLaptop Stand    2     125.00\n\nTotal: USD 250.00`}
            value={text}
            onChange={e => setText(e.target.value)}
            rows={14}
          />
        ) : (
          <div className="file-display">
            <span>📄 {file.name}</span>
            <button type="button" onClick={() => setFile(null)}>Remove</button>
          </div>
        )}

        <label className="file-label">
          <input type="file" accept=".txt,.pdf" onChange={e => setFile(e.target.files[0])} hidden />
          Or attach a file
        </label>

        {error && <div className="error-box">⚠ {error}</div>}

        <button className="btn-primary" type="submit" disabled={loading || (!text && !file)}>
          {loading ? 'Processing…' : 'Extract & Reconcile →'}
        </button>
      </form>
    </div>
  )
}