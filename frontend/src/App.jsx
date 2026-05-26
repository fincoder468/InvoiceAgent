import { Routes, Route, NavLink } from 'react-router-dom'
import Upload from './pages/Upload'
import Dashboard from './pages/Dashboard'
import Report from './pages/Report'
import './App.css'

export default function App() {
  return (
    <div className="app">
      <nav className="nav">
        <span className="nav-brand">⬡ InvoiceAgent</span>
        <div className="nav-links">
          <NavLink to="/" end>Upload</NavLink>
          <NavLink to="/dashboard">Dashboard</NavLink>
        </div>
      </nav>
      <main className="main">
        <Routes>
          <Route path="/"            element={<Upload />} />
          <Route path="/dashboard"   element={<Dashboard />} />
          <Route path="/report/:id"  element={<Report />} />
        </Routes>
      </main>
    </div>
  )
}