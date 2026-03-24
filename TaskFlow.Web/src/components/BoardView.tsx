import React, { useEffect, useState } from 'react';
import api from '../services/api.service';
import { signalRService } from '../services/signalr.service';
import type { BoardDetails } from '../types';
import Column from './Column';
import { useParams, Link } from 'react-router-dom';
import { Layout, Plus, Search, Bell, User, Star, Users, Filter, MoreHorizontal, HelpCircle } from 'lucide-react';

const BoardView: React.FC = () => {
  const { boardId } = useParams<{ boardId: string }>();
  const [board, setBoard] = useState<BoardDetails | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    if (!boardId) return;
    const fetchBoard = async () => {
      try {
        const response = await api.get<BoardDetails>(`/boards/${boardId}`);
        setBoard(response.data);
      } catch (err) {
        console.error(err);
      } finally {
        setLoading(false);
      }
    };

    fetchBoard();
    signalRService.startConnection(boardId);
    
    return () => signalRService.stopConnection();
  }, [boardId]);

  const handleAddCard = async (listId: string) => {
    const title = prompt('Kart başlığı:');
    if (!title) return;

    try {
      await api.post('/cards', { title, boardListId: listId });
      const response = await api.get<BoardDetails>(`/boards/${boardId}`);
      setBoard(response.data);
    } catch (err) {
      console.error(err);
    }
  };

  const handleAddList = async () => {
    const title = prompt('Liste başlığı:');
    if (!title) return;

    try {
      await api.post('/boardlists', { title, boardId, position: board?.lists.length || 0 });
      const response = await api.get<BoardDetails>(`/boards/${boardId}`);
      setBoard(response.data);
    } catch (err) {
      console.error(err);
    }
  };

  if (loading) return <div className="flex-1 flex items-center justify-center font-medium text-text-muted">Yükleniyor...</div>;

  return (
    <div className="flex-1 flex-col h-screen overflow-hidden bg-[var(--bg-color)]">
      {/* App Navbar (Global) */}
      <header className="app-navbar">
        <div className="flex-row-center gap-6">
          <Link to="/" className="flex-row-center gap-2 hover:opacity-80 transition-opacity" style={{ textDecoration: 'none' }}>
            <div className="app-logo">
              <Layout size={16} />
            </div>
            <span className="app-title">TaskFlow</span>
          </Link>
          
          <nav className="nav-links">
            <button className="btn-ghost">Çalışma Alanları</button>
            <button className="btn-ghost">Son Görüntülenen</button>
            <button className="btn-ghost">Önemli</button>
            <button className="btn-ghost">Şablonlar</button>
            <button className="btn-create">
              Oluştur
            </button>
          </nav>
        </div>

        <div className="flex-row items-center gap-3">
          <div className="search-wrapper">
            <Search size={16} className="search-icon" />
            <input 
              type="text" 
              placeholder="Ara..." 
              className="search-input"
            />
          </div>
          <button className="btn-icon">
            <Bell size={18} />
          </button>
          <button className="btn-icon">
            <HelpCircle size={18} />
          </button>
          <div className="user-avatar">
            <User size={16} className="text-white" />
          </div>
        </div>
      </header>

      {/* Secondary Board Header */}
      <div className="board-header">
        <div className="flex-row-center gap-2">
          <h1 className="text-white font-bold text-lg px-2">{board?.title}</h1>
          <button className="btn-icon" title="Yıldızla">
            <Star size={16} />
          </button>
          <div className="w-[1px] h-4 bg-white/10 mx-1" />
          <button className="btn-ghost" title="Görünürlük">
            <Users size={16} />
            <span className="hidden sm:inline">Çalışma Alanı</span>
          </button>
          <div className="w-[1px] h-4 bg-white/10 mx-1" />
          <button className="bg-white/10 hover:bg-white/20 text-white px-3 py-1.5 rounded-[var(--radius-sm)] text-sm font-medium transition-colors">
            Paylaş
          </button>
        </div>

        <div className="flex-row-center gap-2">
           <button className="btn-ghost">
            <Filter size={16} />
            <span>Filtrele</span>
          </button>
          <div className="w-[1px] h-4 bg-white/10 mx-1" />
          <button className="btn-ghost">
            <MoreHorizontal size={16} />
            <span>Menüyü Göster</span>
          </button>
        </div>
      </div>

      {/* Main Board Content */}
      <main className="board-container scroll-smooth">
        {board?.lists.map((list) => (
          <Column 
            key={list.id} 
            id={list.id} 
            title={list.title} 
            cards={list.cards} 
            onAddCard={handleAddCard}
          />
        ))}

        <div className="min-w-[280px]">
          <button 
            onClick={handleAddList}
            className="btn-add-list"
          >
            <Plus size={20} />
            <span>Başka bir liste ekle</span>
          </button>
        </div>
      </main>
    </div>
  );
};

export default BoardView;
