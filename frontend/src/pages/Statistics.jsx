import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import {getTopSongs,getTopArtists, getGlobalTopSongs, getGlobalTopArtists} from "../services/listeningService";

function Statistics() {
    const navigate = useNavigate();

    const [topSongs, setTopSongs] = useState([]);
    const [topArtists, setTopArtists] = useState([]);
    const [globalTopSongs, setGlobalTopSongs] = useState([]);
    const [globalTopArtists, setGlobalTopArtists] = useState([]);

    const [loading, setLoading] = useState(true);
    const [error, setError] = useState("");

    useEffect(() => {
        loadStatistics();
    }, []);

    const loadStatistics = async () => {
        try {
            const storedUser = JSON.parse(sessionStorage.getItem("user"));

            if (!storedUser?.id) {
                navigate("/login");
                return;
            }

            const [
                songsData,
                artistsData,
                globalSongsData,
                globalArtistsData
            ] = await Promise.all([
                getTopSongs(storedUser.id),
                getTopArtists(storedUser.id),
                getGlobalTopSongs(),
                getGlobalTopArtists()
            ]);

            setTopSongs(songsData);
            setTopArtists(artistsData);
            setGlobalTopSongs(globalSongsData);
            setGlobalTopArtists(globalArtistsData);

        } catch (err) {
            console.error("Greska prilikom ucitavanja statistike:", err);
            setError("Nije moguce ucitati statistiku.");
        } finally {
            setLoading(false);
        }
    };

    const renderSongs = (songs, emptyMessage) => (
        songs.length === 0 ? (
            <p>{emptyMessage}</p>
        ) : (
            <div className="statistics-list">
                {songs.map((item) => (
                    <div
                        className="statistics-item"
                        key={item.song.id}
                    >
                        <div>
                            <h3>{item.song.title}</h3>
                            <p>{item.song.album}</p>
                        </div>

                        <span>{item.plays} slusanja</span>
                    </div>
                ))}
            </div>
        )
    );

    const renderArtists = (artists, emptyMessage) => (
        artists.length === 0 ? (
            <p>{emptyMessage}</p>
        ) : (
            <div className="statistics-list">
                {artists.map((item) => (
                    <div
                        className="statistics-item"
                        key={item.artist.id}
                    >
                        <div>
                            <h3>{item.artist.name}</h3>
                        </div>

                        <span>{item.plays} slusanja</span>
                    </div>
                ))}
            </div>
        )
    );

    return (
        <div className="statistics-page">
            <header className="page-header">
                <button
                    onClick={() => navigate("/dashboard")}
                    className="back-button"
                >
                    Nazad na pocetnu
                </button>
            </header>

            <main className="statistics-content">
                <div className="statistics-intro">
                    <h1>Statistika</h1>
                    <p>Pregled muzickih navika i najpopularnijih pesama i izvodjaca.</p>
                </div>

                {loading && <p>Ucitavanje statistike...</p>}

                {error && (
                    <p className="statistics-error">{error}</p>
                )}

                {!loading && !error && (
                    <>
                        <h2 className="statistics-group-title">
                            Moja statistika
                        </h2>

                        <div className="statistics-sections">
                            <section className="statistics-section">
                                <h2>Top 5 pesama</h2>

                                {renderSongs(
                                    topSongs,
                                    "Jos uvek nisi slusao nijednu pesmu."
                                )}
                            </section>

                            <section className="statistics-section">
                                <h2>Top 5 izvodjaca</h2>

                                {renderArtists(
                                    topArtists,
                                    "Jos uvek nisi slusao nijednog izvodjaca."
                                )}
                            </section>
                        </div>

                        <h2 className="statistics-group-title">
                            Globalna statistika
                        </h2>

                        <div className="statistics-sections">
                            <section className="statistics-section">
                                <h2>Top 5 pesama</h2>

                                {renderSongs(
                                    globalTopSongs,
                                    "Jos uvek nema zabelezenih slusanja."
                                )}
                            </section>

                            <section className="statistics-section">
                                <h2>Top 5 izvodjaca</h2>

                                {renderArtists(
                                    globalTopArtists,
                                    "Jos uvek nema zabelezenih slusanja."
                                )}
                            </section>
                        </div>
                    </>
                )}
            </main>
        </div>
    );
}

export default Statistics;