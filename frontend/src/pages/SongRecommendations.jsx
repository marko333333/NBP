import {useEffect, useState} from "react";
import { useNavigate } from "react-router-dom";
import { getSongRecommendations } from "../services/songRecommendationService";
import {getArtists} from "../services/artistService";
import {recordListen} from "../services/listeningService";

const getErrorMessage = (err, fallback) =>
    typeof err.response?.data === "string" ? err.response.data : fallback;

function SongRecommendations(){
    const navigate = useNavigate();

    const [songs, setSongs] = useState([]);
    const [artistNames, setArtistNames] = useState({});
    const [playingSongId, setPlayingSongId] = useState(null);

    const [loading, setLoading] = useState(true);
    const [error, setError] = useState("");
    const [message, setMessage] = useState("");

    useEffect( () => {
        loadData();
    }, [])

    const loadData = async () =>{
        try{
            setLoading(true);
            setError("");

            const [songsData, artistsData] = await Promise.all([
                getSongRecommendations(),
                getArtists()
            ]);

            //id izvodjaca ->ime izvodjaca
            const names = {};

            artistsData.forEach(artist => {
                names[artist.id] = artist.name;
            });
            setSongs(songsData);
            setArtistNames(names);
        }
        catch(err){
            setError(getErrorMessage(err, "Greska prilikom ucitavanja preporuka."));
        }
        finally{
            setLoading(false);
        }
    };

    const handlePlay = async(song) =>{
        //ponovni klik zatvara player
        if(playingSongId === song.id){
            setPlayingSongId(null);
            return;
        }

        setPlayingSongId(song.id);
        setError("");

        try{
            await recordListen(song.id);
            setMessage(`Slusanje pesme "${song.title}" je zabelezeno`);
        }
        catch(err){
            setError(getErrorMessage(err, "Nije moguce zabeleziti slusanje pesme"));
        }
    };

    return(
        <div className="friends-page">
            <header className="page-header">
                <button className="back-button" onClick={() => navigate("/dashboard")}>Nazad na pocetnu</button>
            </header>

            <main className="friends-content">
                <div className="songs-intro">
                    <h2>Preporucene pesme</h2>
                    <p>Pesme koje slusaju tvoji prijatelji</p>
                </div>
                {error && (
                    <p className="friends-error">{error}</p>
                )}

                {message && (
                    <p className="friends-message">{message}</p>
                )}

                {loading ? (
                    <p>Ucitavanje...</p>
                ) : (
                    <div className="friends-list">
                        {songs.map(song => (
                            <div className="song-recommendation" key={song.id}>
                                <div className="friend-item">
                                    <div className="recommendation-song">
                                        {song.coverUrl && (
                                            <img className="recommendation-cover" src={song.coverUrl} alt={song.title}/>
                                        )}

                                        <div className="friend-info">
                                            <h3>{song.title}</h3>
                                            <p>
                                                {artistNames[song.artistId] || "Nepoznat izvodjac"}
                                                {song.album && `${song.album}`}
                                            </p>
                                        </div>
                                    </div>
                                    {song.deezerId && (
                                        <button onClick={ () => handlePlay(song)}>
                                            {playingSongId === song.id ? "Zatvori" : "Pusti"}
                                        </button>
                                    )}
                                </div>

                                {playingSongId === song.id && song.deezerId && (
                                    <iframe
                                        title={`Deezer player - ${song.title}`}
                                        src={`https://widget.deezer.com/widget/dark/track/${song.deezerId}`}
                                        allow="encrypted-media; clipboard-write"
                                        />
                                )}
                            </div>
                        ))}

                        {songs.length === 0 && (
                            <p className="friends-empty">Trenutno nema preporuka.</p>
                        )}
                    </div>
                )}
            </main>
        </div>
    );
}

export default SongRecommendations;