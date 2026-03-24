import * as signalR from '@microsoft/signalr';

class SignalRService {
  private connection: signalR.HubConnection | null = null;

  async startConnection(boardId: string) {
    this.connection = new signalR.HubConnectionBuilder()
      .withUrl(`http://localhost:5197/hubs/board?boardId=${boardId}`, {
        accessTokenFactory: () => localStorage.getItem('token') || '',
      })
      .withAutomaticReconnect()
      .build();

    try {
      await this.connection.start();
      console.log('SignalR connected');
    } catch (err) {
      console.error('SignalR failed', err);
    }
  }

  onCardMoved(callback: (cardId: string, newStatus: string) => void) {
    this.connection?.on('CardMoved', callback);
  }

  stopConnection() {
    this.connection?.stop();
  }
}

export const signalRService = new SignalRService();
