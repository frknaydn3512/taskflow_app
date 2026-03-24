export interface Card {
  id: string;
  title: string;
  status: string;
  position: number;
}

export interface BoardList {
  id: string;
  title: string;
  position: number;
  cards: Card[];
}

export interface BoardDetails {
  id: string;
  title: string;
  lists: BoardList[];
}
