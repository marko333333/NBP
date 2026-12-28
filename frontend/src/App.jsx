import { BrowserRouter, Routes, Route, Navigate } from "react-router-dom";
import "./App.css";
import Login from "./pages/Login";
import Register from "./pages/Register";
import Dashboard from "./pages/Dashboard";
import Songs from "./pages/Songs";
import Playlists from "./pages/Playlists";
import Artists from "./pages/Artists";
import Profile from "./pages/Profile";
import Statistics from "./pages/Statistics";
import Friends from "./pages/Friends";
import SongRecommendations from "./pages/SongRecommendations";
function App() {
    return (
        <BrowserRouter>
            <Routes>
                <Route path="/" element={<Navigate to="/login" replace />} />
                <Route path="/login" element={<Login />} />
                <Route path="/register" element={<Register />} />
                <Route path="/dashboard" element={<Dashboard />} />
                <Route path="/songs" element={<Songs />} />
                <Route path="/playlists" element={<Playlists />} />
                <Route path="/artists" element={<Artists />} />
                <Route path="/profile" element={<Profile />} />
                <Route path="/statistics" element={<Statistics />} />
                <Route path="/friends" element={<Friends />} />
                <Route path="/recommendations" element={<SongRecommendations />} />
            </Routes>
        </BrowserRouter>
    );
}

export default App;