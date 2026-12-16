import { Routes, Route } from 'react-router-dom'
import Inicio from './Pages/Inicio'
import LectorMainPage from './Pages/LectorMainPage'

function App() {

  return (
    <Routes>
      <Route path='/' element={<Inicio />} />
      <Route path='/lectores/:id' element={<LectorMainPage />} />
    </Routes>
  )
}

export default App
