import React, { useEffect, useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import api from '../services/api.service';
import { Layout, Plus, LogOut } from 'lucide-react';

interface Board {
  id: string;
  title: string;
}

interface Workspace {
  id: string;
  name: string;
}

const HomeView: React.FC = () => {
  const [boards, setBoards] = useState<Board[]>([]);
  const [workspaces, setWorkspaces] = useState<Workspace[]>([]);
  const [loading, setLoading] = useState(true);
  const navigate = useNavigate();

  useEffect(() => {
    const fetchData = async () => {
      try {
        const [boardsRes, workspacesRes] = await Promise.all([
          api.get<Board[]>('/boards'),
          api.get<Workspace[]>('/workspaces')
        ]);
        setBoards(boardsRes.data);
        setWorkspaces(workspacesRes.data);
      } catch (err: any) {
        if (err.response?.status === 401) {
          navigate('/login');
        }
      } finally {
        setLoading(false);
      }
    };
    fetchData();
  }, [navigate]);

  const handleLogout = () => {
    localStorage.removeItem('token');
    navigate('/login');
  };

  const handleCreateBoard = async () => {
    if (workspaces.length === 0) {
      alert('Hata: Çalışma alanı bulunamadı. Lütfen tekrar kayıt olun veya destekle iletişime geçin.');
      return;
    }
    const title = prompt('Tahta başlığı:');
    if (!title) return;
    try {
      await api.post('/boards', { 
        title, 
        workspaceId: workspaces[0].id // Varsayılan olarak ilk çalışma alanını kullan
      });
      window.location.reload();
    } catch (err) {
      console.error(err);
      alert('Tahta oluşturulamadı. Lütfen tekrar deneyin.');
    }
  };

  if (loading) return <div className="auth-container text-text-muted font-medium">Sistem hazırlanıyor...</div>;

  return (
    <div style={{ minHeight: '100vh', backgroundColor: 'var(--bg-color)', display: 'flex', flexDirection: 'column' }}>
      
      {/* Global Navbar applied to Home View */}
      <header className="app-navbar">
        <div className="flex-row-center gap-6">
          <div className="flex-row-center gap-2" style={{ textDecoration: 'none' }}>
            <div className="app-logo">
              <Layout size={16} />
            </div>
            <span className="app-title">TaskFlow <span style={{fontSize: '11px', color: 'var(--primary)', marginLeft: '6px', textTransform: 'uppercase', letterSpacing: '0.1em'}}>Premium Dashboard</span></span>
          </div>
        </div>

        <div className="flex-row items-center gap-2">
          <div className="welcome-text hidden sm:flex">
            <span className="welcome-sub">Hoş geldin</span>
            <span className="welcome-name">Kullanıcı</span>
          </div>
          <button onClick={handleLogout} className="btn-logout" title="Çıkış Yap">
            <LogOut size={16} />
            <span style={{ marginLeft: '4px' }}>Çıkış Yap</span>
          </button>
        </div>
      </header>

      {/* Main Content */}
      <main className="dash-container">
        <div className="dash-header">
          <h2 className="dash-title">Senin Tahtaların</h2>
        </div>

        <div className="grid-container">
          {boards.map((board) => (
            <Link key={board.id} to={`/board/${board.id}`} className="board-card">
              <div className="board-card-content">
                <span className="board-card-workspace">{workspaces[0]?.name || 'Workspace'}</span>
                <span className="board-card-title">{board.title}</span>
              </div>
            </Link>
          ))}
          
          <button onClick={handleCreateBoard} className="board-card" style={{ cursor: 'pointer', background: 'transparent', borderStyle: 'dashed', alignItems: 'center', justifyContent: 'center' }}>
            <div className="flex-col items-center gap-2">
              <Plus size={24} className="text-primary" />
              <span style={{ fontSize: '0.95rem', fontWeight: 600, color: 'var(--text-muted)' }}>Yeni Tahta Oluştur</span>
            </div>
          </button>
        </div>
      </main>

    </div>
  );
};

export default HomeView;
