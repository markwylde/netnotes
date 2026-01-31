import { useState } from 'react'
import { getApiBaseUrl } from '../api/client'
import { login, register } from '../api/auth'

type AuthPanelProps = {
  onAuthSuccess: (token: string, email: string) => void
}

export const AuthPanel = ({ onAuthSuccess }: AuthPanelProps) => {
  const [mode, setMode] = useState<'login' | 'register'>('login')
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState('')
  const [loading, setLoading] = useState(false)
  const apiBaseUrl = getApiBaseUrl()

  const handleSubmit = async (event: React.FormEvent) => {
    event.preventDefault()
    setError('')

    if (!apiBaseUrl) {
      setError('Set VITE_API_BASE_URL to connect to the API.')
      return
    }

    if (!email || !password) {
      setError('Email and password are required.')
      return
    }

    try {
      setLoading(true)
      const response =
        mode === 'register' ? await register(email, password) : await login(email, password)
      if (!response?.token) {
        setError('No token returned from API.')
        return
      }
      onAuthSuccess(response.token, email)
    } catch (err) {
      const message =
        typeof err === 'object' && err && 'message' in err
          ? String(err.message)
          : 'Auth failed.'
      setError(message)
    } finally {
      setLoading(false)
    }
  }

  return (
    <div className="auth-panel">
      <div className="auth-card">
        <h1>NetNotes Notes</h1>
        <p>Sign in to manage folders, notes, and tags.</p>
        <div className="auth-tabs">
          <button
            type="button"
            className={mode === 'login' ? 'active' : ''}
            onClick={() => setMode('login')}
          >
            Login
          </button>
          <button
            type="button"
            className={mode === 'register' ? 'active' : ''}
            onClick={() => setMode('register')}
          >
            Register
          </button>
        </div>
        <form onSubmit={handleSubmit}>
          <label>
            Email
            <input
              type="email"
              value={email}
              onChange={(event) => setEmail(event.target.value)}
            />
          </label>
          <label>
            Password
            <input
              type="password"
              value={password}
              onChange={(event) => setPassword(event.target.value)}
            />
          </label>
          {error && <p className="error">{error}</p>}
          <button type="submit" disabled={loading}>
            {loading ? 'Working…' : mode === 'login' ? 'Login' : 'Create account'}
          </button>
        </form>
        {!apiBaseUrl && (
          <p className="warning">
            Add VITE_API_BASE_URL in `client/.env` to enable API calls.
          </p>
        )}
      </div>
    </div>
  )
}
