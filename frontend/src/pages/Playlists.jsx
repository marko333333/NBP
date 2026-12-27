import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import api from "../services/api";

function Playlists() {
    const navigate = useNavigate();

    const user = JSON.parse(sessionStorage.getItem("user") || "null");

    const [playlists, setPlaylists] = useState([]);
    const [selectedPlaylist, setSelectedPlaylist] = useState(null);
    const [songs, setSongs] = useState([]);

    const [playlistName, setPlaylistName] = useState("");
    const [editingPlaylistId, setEditingPlaylistId] = useState(null);
    const [editedPlaylistName, setEditedPlaylistName] = useState("");
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState("");
    const [message, setMessage] = useState("");

    //ucitavanje playlista prijavljenog korisnika
    const loadPlaylists = async () => {
        try {
            const response = await api.get(`/playlists/user/${user.id}`);
            setPlaylists(response.data);
        } catch (err) {
            setError("Doslo je do greske prilikom ucitavanja plejlista");
        }
    };

    useEffect(() => {
        if (!user) {
            navigate("/login");
            return;
        }

        loadPlaylists();
    }, []);

    //kreiranje nove plejliste
    const handleCreatePlaylist = async (e) => {
        e.preventDefault();

        if (!playlistName.trim()) {
            setError("Unesi naziv plejliste");
            return;
        }

        try {
            setError("");
            setMessage("");

            await api.post("/playlists", {
                name: playlistName
            });

            setPlaylistName("");
            setMessage("Plejliste je uspesno kreirana");

            await loadPlaylists();
        } catch (err) {
            setError("Nije moguce kreirati plejlistu");
        }
    };

    //pokretanje preimenovanja plejliste
    const handleStartRename = (playlist) => {
        setEditingPlaylistId(playlist.id);
        setEditedPlaylistName(playlist.name);
        setError("");
        setMessage("");
    };

    //otkazivanje preimenovanja
    const handleCancelRename = () => {
        setEditingPlaylistId(null);
        setEditedPlaylistName("");
    };

    //cuvanje novog naziva
    const handleRenamePlaylist = async (e, playlistId) => {
        e.preventDefault();
        if (!editedPlaylistName.trim()) {
            setError("Naziv plejliste ne moze biti prazan");
            return;
        }

        try {
            setError("");
            setMessage("");

            const newName = editedPlaylistName.trim();

            await api.put(`/playlists/${playlistId}`, {
                name: newName
            });

            setPlaylists((currentPlaylists) =>
                currentPlaylists.map((playlist) =>
                    playlist.id === playlistId
                        ? { ...playlist, name: newName }
                        : playlist
                )
            );
            if (selectedPlaylist?.id === playlistId) {
                setSelectedPlaylist((current) => ({
                    ...current,
                    name: newName
                }));
            }

            setEditingPlaylistId(null);
            setEditedPlaylistName("");
            setMessage("Naziv plejliste je uspesno promenjen");
        } catch (err) {
            console.error("Greska pri preimenovanju plejliste:", err);
            setError("Nije moguce promeniti naziv plejliste");
        }
    };

    //otvaranje plejliste i ucitavanje njenih pesama
    const handleOpenPlaylist = async (playlist) => {
        try {
            setError("");
            setMessage("");
            setLoading(true);

            const response = await api.get(
                `/playlists/${playlist.id}/songs`
            );

            setSelectedPlaylist(playlist);
            setSongs(response.data);
        } catch (err) {
            setError("Nije moguce ucitati pesme iz plejliste");
        } finally {
            setLoading(false);
        }
    };

    //uklanjanje pesme iz plejliste
    const handleRemoveSong = async (songId) => {
        try {
            setError("");

            await api.delete(
                `/playlists/${selectedPlaylist.id}/songs/${songId}`
            );

            setSongs((currentSongs) =>
                currentSongs.filter((song) => song.id !== songId)
            );

            setMessage("Pesma je uklonjena iz plejliste");
        } catch (err) {
            setError("Nije moguce ukloniti pesmu.");
        }
    };

    // Brisanje plejliste
    const handleDeletePlaylist = async (playlistId) => {
        const confirmed = window.confirm(
            "Da li sigurno zelis da obrises ovu plejlistu?"
        );

        if (!confirmed) return;

        try {
            await api.delete(`/playlists/${playlistId}`);

            setPlaylists((currentPlaylists) =>
                currentPlaylists.filter(
                    (playlist) => playlist.id !== playlistId
                )
            );

            if (selectedPlaylist?.id === playlistId) {
                setSelectedPlaylist(null);
                setSongs([]);
            }

            setMessage("Plejliste je uspesno obrisana");
        } catch (err) {
            setError("Nije moguce obrisati plejlistu");
        }
    };

    return (
        <div className="playlists-page">
            <header className="page-header">

                <button
                    className="back-button"
                    onClick={() => navigate("/dashboard")} >
                    Nazad na pocetnu
                </button>
            </header>

            <main className="playlists-content">
                <section className="playlists-intro">
                    <h1>Moje plejliste</h1>
                </section>

                <form className="playlist-create-form" onSubmit={handleCreatePlaylist}>
                    <input
                        type="text"
                        placeholder="Naziv nove plejliste"
                        value={playlistName}
                        onChange={(e) => setPlaylistName(e.target.value)}
                    />

                    <button type="submit">
                        Kreiraj plejlistu
                    </button>
                </form>

                {error && <p className="playlists-error">{error}</p>}
                {message && <p className="playlists-message">{message}</p>}

                <section className="playlists-section">
                    <h2>Tvoje plejliste</h2>

                    {playlists.length === 0 ? (
                        <p className="playlists-empty">
                            Jos uvek nemas kreiranih plejlista
                        </p>
                    ) : (
                        <div className="playlists-list">
                            {playlists.map((playlist) => (
                                <div
                                    className="playlist-item"
                                    key={playlist.id} >
                                    <div className="playlist-name-container">
                                        {editingPlaylistId === playlist.id ? (
                                            <form
                                                className="playlist-rename-form"
                                                onSubmit={(e) => handleRenamePlaylist(e, playlist.id)}
                                            >
                                                <input
                                                    type="text"
                                                    value={editedPlaylistName}
                                                    onChange={(e) => setEditedPlaylistName(e.target.value)}
                                                    autoFocus
                                                />

                                                <button type="submit">Sacuvaj</button>

                                                <button
                                                    type="button"
                                                    onClick={handleCancelRename}
                                                >
                                                    Otkazi
                                                </button>
                                            </form>
                                        ) : (
                                            <h3>{playlist.name}</h3>
                                        )}
                                    </div>

                                    <div className="playlist-actions">
                                        <button
                                            onClick={() =>
                                                handleOpenPlaylist(playlist)
                                            }>
                                            Otvori
                                        </button>
                                        
                                        <button
                                            type="button"
                                            onClick={() => handleStartRename(playlist)}
                                        >
                                            Preimenuj
                                        </button>

                                        <button
                                            onClick={() =>
                                                handleDeletePlaylist(playlist.id)
                                            } >
                                            Obrisi
                                        </button>
                                    </div>
                                </div>
                            ))}
                        </div>
                    )}
                </section>

                {selectedPlaylist && (
                    <section className="playlist-songs-section">
                        <div className="playlist-songs-heading">
                            <h2>{selectedPlaylist.name}</h2>

                            <button
                                onClick={() => {
                                    setSelectedPlaylist(null);
                                    setSongs([]);
                                }}>
                                Zatvori
                            </button>
                        </div>

                        {loading ? (
                            <p>Ucitavanje pesama...</p>
                        ) : songs.length === 0 ? (
                            <p className="playlists-empty">
                                Ova plejlista jos uvek nema pesama.
                            </p>
                        ) : (
                            <div className="playlist-songs-list">
                                {songs.map((song) => (
                                    <div
                                        className="playlist-song-item"
                                        key={song.id}
                                    >
                                        {song.coverUrl && (
                                            <img
                                                src={song.coverUrl}
                                                alt={song.title}
                                            />
                                        )}

                                        <div className="playlist-song-info">
                                            <h3>{song.title}</h3>
                                            <p>{song.album}</p>
                                        </div>

                                        <button
                                            onClick={() =>
                                                handleRemoveSong(song.id)
                                            }
                                        >
                                            Ukloni
                                        </button>
                                    </div>
                                ))}
                            </div>
                        )}
                    </section>
                )}
            </main>
        </div>
    );
}

export default Playlists;