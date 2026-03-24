import React from 'react';
import type { Card as CardType } from '../types';
import { MessageSquare, Paperclip, AlignLeft } from 'lucide-react';

const Card: React.FC<CardType> = ({ title }) => {
  // Randomly assigned labels for visual presentation
  const labels = [
    { color: '#10b981', width: '48px' }, // emerald
    { color: '#3b82f6', width: '64px' }, // blue
    { color: '#f59e0b', width: '40px' }, // amber
    { color: '#a855f7', width: '56px' }, // purple
    { color: '#f43f5e', width: '32px' }, // rose
  ];
  
  // Predictably pseudo-random based on title length
  const labelCount = (title.length % 3);
  const selectedLabels = labels.slice(0, labelCount === 0 ? 1 : labelCount);
  const showDescription = title.length % 2 === 0;
  const showAttachments = title.length % 5 === 0;
  const showComments = title.length % 4 === 0;
  const commentsCount = (title.length % 5) + 1;
  const showAvatar = title.length % 3 !== 0;

  return (
    <div className="task-card group">
      {/* Labels */}
      {selectedLabels.length > 0 && (
        <div className="label-row">
          {selectedLabels.map((l, i) => (
            <div key={i} className="label-item" style={{ width: l.width, backgroundColor: l.color }} />
          ))}
        </div>
      )}
      
      {/* Title */}
      <p className="card-title">
        {title}
      </p>
      
      {/* Indicators and Avatars */}
      <div className="card-footer">
        <div className="card-icons">
          {showDescription && (
            <div className="card-icon-item" title="Bu kartın bir açıklaması var.">
              <AlignLeft size={16} />
            </div>
          )}
          {showComments && (
            <div className="card-icon-item" title="Yorumlar">
              <MessageSquare size={15} />
              <span>{commentsCount}</span>
            </div>
          )}
          {showAttachments && (
            <div className="card-icon-item" title="Eklentiler">
              <Paperclip size={15} />
              <span>2</span>
            </div>
          )}
        </div>
        
        {/* Assignee Avatar */}
        {showAvatar && (
          <div className="card-avatar">
            <div className="card-avatar-inner">
              {title.charAt(0).toUpperCase()}
            </div>
          </div>
        )}
      </div>
    </div>
  );
};

export default Card;
