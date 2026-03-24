import React from 'react';
import { MoreHorizontal, Plus } from 'lucide-react';
import type { Card as CardType } from '../types';
import Card from './Card';

interface ColumnProps {
  id: string;
  title: string;
  cards: CardType[];
  onAddCard: (listId: string) => void;
}

const Column: React.FC<ColumnProps> = ({ id, title, cards, onAddCard }) => {
  return (
    <div className="list-container">
      {/* List Header */}
      <div className="list-header">
        <h3>{title}</h3>
        <button className="btn-icon">
          <MoreHorizontal size={18} />
        </button>
      </div>

      {/* Card List Area */}
      <div className="list-cards custom-scrollbar">
        {cards?.map((card) => (
          <Card key={card.id} {...card} />
        ))}
      </div>

      {/* Add Card Footer */}
      <div className="list-footer">
        <button 
          onClick={() => onAddCard(id)}
          className="btn-add-card"
        >
          <Plus size={18} />
          <span>Bir kart ekle</span>
        </button>
      </div>
    </div>
  );
};

export default Column;
