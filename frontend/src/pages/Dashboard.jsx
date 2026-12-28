import { useNavigate } from "react-router-dom";

function Dashboard() {
    const navigate = useNavigate();
    const user = JSON.parse(sessionStorage.getItem("user"));

    const handleLogout = () => {
        sessionStorage.removeItem("token");
        sessionStorage.removeItem("user");
        navigate("/login");
    };

    return (
        <div className="dashboard">
            <header className="page-header">
                 <div className="dashboard-header-actions">
                    <button
                        className="profile-button"
                        onClick={() => navigate("/profile")}
                    >
                        Moj profil
                    </button>

                    <button className="logout-button" onClick={handleLogout}>
                        Odjavi se
                    </button>
                </div>

            </header>

            <main className="dashboard-content">
                <section className="dashboard-intro">
                    <span className="eyebrow">
                        TVOJ LICNI MUZICKI PROSTOR
                    </span>

                    <p>
                        Dobro došao/la, {user?.username}!
                    </p>
                </section>

                <section className="dashboard-options">
                    <button
                        className="dashboard-item songs-item"
                        onClick={() => navigate("/songs")}
                    >
                        <span className="item-number">01 / PESME</span>
                        <span className="item-title">Pesme</span>
                    </button>

                    <button
                        className="dashboard-item artists-item"
                        onClick={() => navigate("/artists")}
                    >
                        <span className="item-number">02 / IZVOĐAČI</span>
                        <span className="item-title">Izvođači</span>
                    </button>

                    <button
                        className="dashboard-item playlists-item"
                        onClick={() => navigate("/playlists")}
                    >
                        <span className="item-number">03 / ORGANIZACIJA</span>
                        <span className="item-title">Plejliste</span>
                    </button>

                    <button
                        className="dashboard-item stats-dashboard-item"
                        onClick={() => navigate("/statistics")}
                    >
                        <span className="item-number">04 / TVOJA MUZIKA</span>
                        <span className="item-title">Statistika</span>
                    </button>
                     <button
                        className="dashboard-item friends-dashboard-item"
                        onClick={() => navigate("/friends")}
                    >
                        <span className="item-number">05 / Prijatelji</span>
                        <span className="item-title">Prijatelji</span>
                    </button>

                    <button
                        className="dashboard-item friends-dashboard-item"
                        onClick={() => navigate("/recommendations")}
                    >
                        <span className="item-number">06 / Preporuke pesama</span>
                        <span className="item-title">Preporuke pesama</span>
                    </button>
                
                    
                </section>

            </main>
        </div>
    );
}

export default Dashboard;