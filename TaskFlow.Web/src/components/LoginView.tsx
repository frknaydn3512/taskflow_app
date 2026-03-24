import React, { useState } from 'react';
import { useNavigate, Link } from 'react-router-dom';
import api from '../services/api.service';
import { Layout } from 'lucide-react';

const LoginView: React.FC = () => {
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [loading, setLoading] = useState(false);
  const navigate = useNavigate();

  const handleLogin = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      const response = await api.post('/auth/login', { email, password });
      localStorage.setItem('token', response.data.token);
      navigate('/');
    } catch (err) {
      alert('Giriş başarısız! E-posta veya şifre hatalı.');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="auth-container">
      <div className="auth-card">
        
        <div className="auth-header">
          <div className="w-12 h-12 rounded-xl bg-primary flex-center shadow-lg shadow-primary/20 mb-4">
            <Layout size={24} className="text-white" />
          </div>
          <h1 className="font-bold text-2xl text-white mb-1">TaskFlow'a Giriş Yap</h1>
          <p className="text-sm text-text-muted">Premium Yönetim Çalışma Alanı</p>
        </div>

        <form onSubmit={handleLogin}>
          <div className="input-group">
            <label className="input-label">E-posta</label>
            <input 
              type="email" 
              className="input-field" 
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              placeholder="user@example.com"
              required
            />
          </div>
          
          <div className="input-group">
            <label className="input-label">Şifre</label>
            <input 
              type="password" 
              className="input-field" 
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              placeholder="••••••••"
              required
            />
          </div>
          
          <button type="submit" className="btn-primary" disabled={loading}>
            {loading ? 'Giriş yapılıyor...' : 'Giriş Yap'}
          </button>

          <div className="auth-footer">
            <span className="text-text-dim">Hesabınız yok mu? </span>
            <Link to="/register" className="auth-link">
              Hemen Kaydol
            </Link>
          </div>
        </form>

      </div>
    </div>
  );
};

export default LoginView;
