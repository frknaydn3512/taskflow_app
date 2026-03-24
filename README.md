# TaskFlow 🚀 

**Premium Task Management Workspace**

TaskFlow is a high-performance, meticulously designed task and project management dashboard. Built with modern architectures and a focus on premium user experience, it blends the robust organizational power of Trello with the sleek, professional aesthetics of tools like Linear.

## ✨ Features

- **Premium Dark UI:** A custom-built, semantic CSS dark theme offering a sophisticated, high-density layout.
- **Real-Time Collaboration:** Powered by SignalR to keep your boards, lists, and tasks synchronized instantly across all clients.
- **Multi-Tenant Architecture:** Secure data isolation by organizational `TenantId` designed for enterprise scalability.
- **Robust Authentication:** JWT-based secure login and registration flow.
- **Board Management:** Create unlimited workspaces and boards to organize teams efficiently.
- **Drag & Drop Ready Layouts:** Smooth lists and cards with labels, member avatars, and attachment indicators.

## 🛠️ Tech Stack

**Frontend:**
- React 19 + TypeScript
- Vite (Ultra-fast HMR and building)
- Lucide React (Crisp iconography)
- Framer Motion (Subtle, professional animations)
- Vanilla CSS Rules (Zero-dependency, high-performance styling)

**Backend:**
- ASP.NET Core Web API (.NET)
- Entity Framework Core
- PostgreSQL (Database)
- SignalR (WebSockets)

## 🚀 Getting Started

### Prerequisites
- [Node.js](https://nodejs.org/) & npm
- [.NET Core SDK](https://dotnet.microsoft.com/)
- [Docker](https://www.docker.com/) (For PostgreSQL database)

### 1. Database Setup (Docker)
Ensure your Docker daemon is running, then spin up the PostgreSQL database:
```bash
docker-compose up -d
```
*The database automatically exposes port 5433.*

### 2. Backend Setup
Navigate into the API directory, apply Entity Framework migrations, and start the server:
```bash
cd TaskFlow.API
dotnet ef database update
dotnet run
```

### 3. Frontend Setup
Navigate into the Web directory, install the required packages, and run the Vite development server:
```bash
cd TaskFlow.Web
npm install
npm run dev
```

Visit the local URL provided by Vite (usually `http://localhost:5173`) to start using TaskFlow!

## 📸 Screenshots
![alt text](image.png)
![alt text](image-1.png)
![alt text](image-2.png)
*(Add your screenshots here before pushing to showcase the beautiful dark UI!)*

## 📄 License
This project is licensed under the MIT License.
