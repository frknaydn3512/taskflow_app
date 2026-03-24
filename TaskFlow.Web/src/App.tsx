import { BrowserRouter as Router, Routes, Route, Navigate } from 'react-router-dom'
import HomeView from './components/HomeView'
import LoginView from './components/LoginView'
import RegisterView from './components/RegisterView'
import BoardView from './components/BoardView'

const PrivateRoute = ({ children }: { children: React.ReactNode }) => {
  const token = localStorage.getItem('token')
  return token ? <>{children}</> : <Navigate to="/login" />
}

function App() {
  return (
    <Router>
      <div className="flex-1 flex-col h-screen">
        <Routes>
          <Route path="/login" element={<LoginView />} />
          <Route path="/register" element={<RegisterView />} />
          <Route 
            path="/" 
            element={
              <PrivateRoute>
                <HomeView />
              </PrivateRoute>
            } 
          />
          <Route 
            path="/board/:boardId" 
            element={
              <PrivateRoute>
                <BoardView />
              </PrivateRoute>
            } 
          />
        </Routes>
      </div>
    </Router>
  )
}

export default App
