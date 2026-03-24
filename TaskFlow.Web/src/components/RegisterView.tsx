import React, { useState } from 'react';
import { useNavigate, Link } from 'react-router-dom';
import api from '../services/api.service';
import { Layout } from 'lucide-react';

const RegisterView: React.FC = () => {
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [tenantId, setTenantId] = useState('');
  const [loading, setLoading] = useState(false);
  const navigate = useNavigate();

  const handleRegister = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      await api.post('/auth/register', { email, password, tenantId });
      alert('Kayıt başarılı! Şimdi giriş yapabilirsiniz.');
      navigate('/login');
    } catch (err) {
      alert('Kayıt başarısız! E-posta kullanılıyor olabilir.');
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
          <h1 className="font-bold text-2xl text-white mb-1">Hesap Oluştur</h1>
          <p className="text-sm text-text-muted">TaskFlow ile görev kontrolünü elinize alın.</p>
        </div>

        <form onSubmit={handleRegister}>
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
              minLength={6}
            />
          </div>

          <div className="input-group">
            <label className="input-label">Organizasyon ID</label>
            <input 
              type="text" 
              className="input-field" 
              value={tenantId}
              onChange={(e) => setTenantId(e.target.value)}
              placeholder="Örn: sirketim-2024"
              required
            />
            <p className="text-[11px] text-text-muted mt-1 ml-1 leading-tight">
              Verileriniz bu organizasyon altında %100 izole edilecektir.
            </p>
          </div>
          
          <button type="submit" className="btn-primary" disabled={loading}>
            {loading ? 'Hesap oluşturuluyor...' : 'Hesabımı Oluştur'}
          </button>

          <div className="auth-footer">
            <span className="text-text-dim">Zaten bir hesabınız var mı? </span>
            <Link to="/login" className="auth-link">
              Giriş Yap
            </Link>
          </div>
        </form>

      </div>
    </div>
  );
};

export default RegisterView;
