import { useNavigate } from "react-router-dom";

function Dashboard() {
    const navigate = useNavigate();

    const user = JSON.parse(localStorage.getItem("user"));

    const handleLogout = () => {
        localStorage.removeItem("token");
        localStorage.removeItem("user");
        navigate("/login");
    };

    return (
        <div className="dashboard">
            <header className="dashboard-header">
                <h1>Music Tracker</h1>
                <button onClick={handleLogout}>Odjavi se</button>
            </header>

            <main className="dashboard-content">
                <h2>
                    Dobrodošao/la, {user?.username}!
                </h2>
                <p>Prati svoju muzičku aktivnost na jednom mestu.</p>

                <div className="dashboard-options">
                    <button onClick={() => navigate("/songs")}>
                        Pesme
                    </button>

                    <button onClick={() => navigate("/artists")}>
                        Izvođači
                    </button>

                    <button onClick={() => navigate("/playlists")}>
                        Plejliste
                    </button>

                    <button onClick={() => navigate("/statistics")}>
                        Statistika
                    </button>
                </div>
            </main>
        </div>
    );
}

export default Dashboard;