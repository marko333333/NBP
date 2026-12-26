import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import { getArtists, deleteArtist } from "../services/artistService";
import { getArtistListeningStats } from "../services/listeningService";

function Artists() {
    const navigate = useNavigate();

    const [artists, setArtists] = useState([]);
    const [listeningStats, setListeningStats] = useState({});
    const [search, setSearch] = useState("");
    const [sort, setSort] = useState("name");
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState("");
    const [deletingId, setDeletingId] = useState(null);

    useEffect(() => {
        loadArtists();
    }, []);

    const loadArtists = async () => {
    try {
        const artistsData = await getArtists();
        setArtists(artistsData);
    } catch (err) {
        setError("Greska prilikom ucitavanja izvodjaca.");
        setLoading(false);
        return;
    }

    try {
        const statsData = await getArtistListeningStats();
        setListeningStats(statsData);
    } catch (err) {
        console.error("Greska prilikom ucitavanja statistike:", err);
        setListeningStats({});
    } finally {
        setLoading(false);
    }
};

    const handleDelete = async (artist) => {
        const confirmed = window.confirm(
            `Da li sigurno zelis da obrises izvodjaca ${artist.name} i sve njegove pesme?`
        );

        if (!confirmed) return;

        try {
            setDeletingId(artist.id);
            setError("");

            await deleteArtist(artist.id);

            setArtists((previousArtists) =>
                previousArtists.filter((item) => item.id !== artist.id)
            );
        } catch (err) {
            setError("Greska prilikom brisanja izvodjaca.");
        } finally {
            setDeletingId(null);
        }
    };

    const filteredArtists = artists
        .filter((artist) =>
            artist.name.toLowerCase().includes(search.toLowerCase())
        )
        .sort((a, b) => {
            if (sort === "songs") {
                return (listeningStats[b.id] || 0) -
                       (listeningStats[a.id] || 0);
            }

            return a.name.localeCompare(b.name);
        });

    return (
        <div className="artists-page">
            <header className="page-header">
                <button
                    className="back-button"
                    onClick={() => navigate("/dashboard")}
                >
                    Nazad na pocetnu
                </button>
            </header>

            <main className="artists-content">
                <div className="artists-intro">
                    <h1>Izvodjaci</h1>
                    <p>
                        Pregled izvodjaca i pesama koje si slusao
                    </p>
                </div>

                {!loading && !error && (
                    <div className="artists-controls">
                        <input
                            type="text"
                            placeholder="Pretrazi izvodjace..."
                            value={search}
                            onChange={(e) => setSearch(e.target.value)}
                        />

                        <select
                            value={sort}
                            onChange={(e) => setSort(e.target.value)}
                        >
                            <option value="name">Sortiraj po imenu</option>
                            <option value="songs">
                                Najvise slusanih pesama
                            </option>
                        </select>
                    </div>
                )}

                {loading && <p>Ucitavanje izvodjaca...</p>}

                {error && (
                    <p className="artists-error">{error}</p>
                )}

                {!loading && !error && artists.length === 0 && (
                    <p className="artists-empty">
                        Jos uvek nema dodatih izvodjaca.
                    </p>
                )}

                {!loading && !error && artists.length > 0 &&
                    filteredArtists.length === 0 && (
                        <p className="artists-empty">
                            Nema izvodjaca koji odgovaraju pretrazi.
                        </p>
                )}

                {!loading && !error && filteredArtists.length > 0 && (
                    <div className="artists-list">
                        {filteredArtists.map((artist) => (
                            <div className="artist-item" key={artist.id}>
                                <div className="artist-info">
                                    <h3>{artist.name}</h3>

                                    <p>
                                        {listeningStats[artist.id] || 0}{" "}
                                        razlicitih slusanih pesama
                                    </p>
                                </div>

                                <button
                                    className="artist-delete-button"
                                    onClick={() => handleDelete(artist)}
                                    disabled={deletingId === artist.id}
                                >
                                    {deletingId === artist.id
                                        ? "Brisanje..."
                                        : "Obrisi"}
                                </button>
                            </div>
                        ))}
                    </div>
                )}
            </main>
        </div>
    );
}

export default Artists;