import { useState, useEffect } from "react";
import { useNavigate } from "react-router-dom";
import { searchSongs, importSong } from "../services/songService";
import { recordListen } from "../services/listeningService";
import api from "../services/api";

function Songs() {
    const navigate = useNavigate();

    const [query, setQuery] = useState("");
    const [songs, setSongs] = useState([]);
    const [selectedSong, setSelectedSong] = useState(null);

    const [playlists, setPlaylists] = useState([]);
    const [activeSong, setActiveSong] = useState(null);
    const [selectedPlaylistId, setSelectedPlaylistId] = useState("");

    const [loading, setLoading] = useState(false);
    const [adding, setAdding] = useState(false);
    const [error, setError] = useState("");
    const [message, setMessage] = useState("");

    //ucitavanje plejlista korisnika
    useEffect(() => {
        const loadPlaylists = async () => {
            try {
                const user = JSON.parse(
                    sessionStorage.getItem("user") || "null"
                );

                if (!user) {
                    navigate("/login");
                    return;
                }

                const response = await api.get(
                    `/playlists/user/${user.id}`
                );

                setPlaylists(response.data);
            } catch (err) {
                console.error("Greska pri ucitavanju plejlista:", err);
                setError("Nije moguće ucitati tvoje plejliste.");
            }
        };

        loadPlaylists();
    }, [navigate]);

    // Pretraga pesama
    const handleSearch = async (e) => {
        e.preventDefault();

        if (!query.trim()) {
            return;
        }

        setLoading(true);
        setError("");
        setMessage("");
        setSongs([]);
        setSelectedSong(null);
        setActiveSong(null);

        try {
            const data = await searchSongs(query);
            setSongs(data);
        } catch (err) {
            console.error("Greska pri pretrazi:", err);
            setError("Pretraga pesama nije uspela. Pokusaj ponovo.");
        } finally {
            setLoading(false);
        }
    };

    const handlePlaySong = async (song) => {
        setError("");
        setMessage("");

        try {
            //prvo proveravamo da li je pesma u redis-u
            const importedSong = await importSong(song.deezerId);

            //belezimo slusanje za trenutno prijavljenog korisnika
            await recordListen(importedSong.id);

            //otvaramo Deezer plejer
            setSelectedSong(song);
        } catch (err) {
            console.error("Greska pri pustanju pesme:", err);
            setError("Pesmu nije moguce pustiti. Pokusaj ponovo.");
        }
    };


    //otvaranje izbora plejliste
    const handleOpenPlaylistPicker = (song) => {
        setError("");
        setMessage("");
        setSelectedPlaylistId("");
        setActiveSong(
            activeSong?.deezerId === song.deezerId ? null : song
        );
    };

    //dodavanje pesme u izabranu plejlistu
    const handleAddToPlaylist = async () => {
        if (!activeSong || !selectedPlaylistId) {
            setError("Izaberi plejlistu.");
            return;
        }

        setAdding(true);
        setError("");
        setMessage("");

        try {
            //prvo uvozimo pesmu u Redis
            const importedSong = await importSong(activeSong.deezerId);

            //zatim je dodajemo u izabranu plejlistu
            await api.post(
                `/playlists/${selectedPlaylistId}/songs/${importedSong.id}`
            );

            const playlist = playlists.find(
                (item) => String(item.id) === selectedPlaylistId
            );

            setMessage(
                `"${activeSong.title}" je dodata u plejlistu "${playlist.name}".`
            );

            setActiveSong(null);
            setSelectedPlaylistId("");
        } catch (err) {
            console.error("Greska pri dodavanju pesme:", err);
            setError("Pesmu nije moguce dodati u plejlistu. Pokusaj ponovo" );
        } finally {
            setAdding(false);
        }
    };

    //formatiranje trajanja pesme
    const formatDuration = (seconds) => {
        const minutes = Math.floor(seconds / 60);
        const remainingSeconds = seconds % 60;

        return `${minutes}:${String(remainingSeconds).padStart(2, "0")}`;
    };

    return (
        <div className="songs-page">
            <header className="page-header">
                <button
                    className="back-button"
                    onClick={() => navigate("/dashboard")}
                >
                    Nazad na pocetnu
                </button>
            </header>

            <main className="songs-content">
                <div className="songs-intro">
                    <h2>Pesme</h2>
                </div>

                <form className="songs-search" onSubmit={handleSearch}>
                    <input
                        type="text"
                        value={query}
                        onChange={(e) => setQuery(e.target.value)}
                        placeholder="Unesi naziv pesme ili izvodjača..."
                    />

                    <button type="submit" disabled={loading}>
                        {loading ? "Pretrazivanje..." : "Pretrazi"}
                    </button>
                </form>

                {error && <p className="songs-error">{error}</p>}
                {message && <p className="songs-message">{message}</p>}

                {selectedSong && (
                    <section className="song-player">
                        <div className="song-player-heading">
                            <div>
                                <span className="eyebrow">
                                    SADA SE REPRODUKUJE
                                </span>
                                <h3>{selectedSong.title}</h3>
                                <p>{selectedSong.artistName}</p>
                            </div>

                            <button
                                className="player-close"
                                onClick={() => setSelectedSong(null)}
                            >
                                Zatvori
                            </button>
                        </div>

                        <iframe
                            title={`Deezer plejer - ${selectedSong.title}`}
                            src={`https://widget.deezer.com/widget/dark/track/${selectedSong.deezerId}`}
                            width="100%"
                            height="90"
                            frameBorder="0"
                            allow="encrypted-media"
                        />
                    </section>
                )}

                {songs.length > 0 && (
                    <section className="songs-results">
                        <div className="songs-section-heading">
                            <h3>Rezultati pretrage</h3>
                            <span>{songs.length} pesama</span>
                        </div>

                        <div className="songs-list">
                            {songs.map((song) => (
                                <div
                                    className="song-item"
                                    key={song.deezerId}
                                >
                                    <img
                                        src={song.coverUrl}
                                        alt={`Omot albuma ${song.album}`}
                                    />

                                    <div className="song-info">
                                        <h3>{song.title}</h3>
                                        <p>{song.artistName}</p>
                                        <span>{song.album}</span>
                                    </div>

                                    <span className="song-duration">
                                        {formatDuration(song.durationSeconds)}
                                    </span>

                                    <div className="song-actions">
                                        <button
                                            className="play-button"
                                            onClick={() => handlePlaySong(song)}
                                        >
                                            Pusti
                                        </button>

                                        <button
                                            className="save-button"
                                            onClick={() =>
                                                handleOpenPlaylistPicker(song)
                                            }
                                        >
                                            Dodaj u plejlistu
                                        </button>
                                    </div>

                                    {activeSong?.deezerId === song.deezerId && (
                                        <div className="playlist-picker">
                                            {playlists.length === 0 ? (
                                                <p>
                                                    Jos uvek nemas plejlistu
                                                </p>
                                            ) : (
                                                <>
                                                    <select
                                                        value={selectedPlaylistId}
                                                        onChange={(e) =>
                                                            setSelectedPlaylistId(
                                                                e.target.value
                                                            )
                                                        }
                                                    >
                                                        <option value="">
                                                            Izaberi plejlistu
                                                        </option>

                                                        {playlists.map((playlist) => (
                                                            <option
                                                                key={playlist.id}
                                                                value={playlist.id}
                                                            >
                                                                {playlist.name}
                                                            </option>
                                                        ))}
                                                    </select>

                                                    <button
                                                        onClick={handleAddToPlaylist}
                                                        disabled={
                                                            adding || !selectedPlaylistId
                                                        }
                                                    >
                                                        {adding ? "Dodavanje..." : "Potvrdi"}
                                                    </button>
                                                </>
                                            )}
                                        </div>
                                    )}
                                </div>
                            ))}
                        </div>
                    </section>
                )}

                {songs.length === 0 && !loading && query && !error && (
                    <p className="songs-empty">
                        Nema pronadjenih pesama
                    </p>
                )}
            </main>
        </div>
    );
}

export default Songs;