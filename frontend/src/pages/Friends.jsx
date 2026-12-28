import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";

import {searchUsers,sendFriendRequest,getReceivedRequests,getSentRequests,acceptFriendRequest,rejectFriendRequest,cancelFriendRequest,
    getFriends,
    removeFriend,
    getMutualFriends,
    getFriendRecommendations
} from "../services/friendshipService";
const formatNames = (names, total) =>
    names.join(", ") + (total > names.length ? "..." : "");

function Friends() {
    const navigate = useNavigate();

    const [searchQuery, setSearchQuery] = useState("");
    const [searchResults, setSearchResults] = useState([]);

    const [friends, setFriends] = useState([]);
    const [receivedRequests, setReceivedRequests] = useState([]);
    const [sentRequests, setSentRequests] = useState([]);
    const [recommendations, setRecommendations] = useState([]);

    const [mutualFriends, setMutualFriends] = useState([]);
    const [selectedUser, setSelectedUser] = useState(null);

    const [loading, setLoading] = useState(true);
    const [error, setError] = useState("");
    const [message, setMessage] = useState("");

    useEffect(() => {
        loadData();
    }, []);

    const loadData = async () => {
        try {
            setLoading(true);
            setError("");

            const [friendsData,receivedData,sentData,recommendationsData] = await Promise.all([
                getFriends(),
                getReceivedRequests(),
                getSentRequests(),
                getFriendRecommendations()
            ]);

            setFriends(friendsData);
            setReceivedRequests(receivedData);
            setSentRequests(sentData);
            setRecommendations(recommendationsData);
        } catch (err) {
            setError(
                err.response?.data || "Greska prilikom ucitavanja podataka"
            );
        } finally {
            setLoading(false);
        }
    };

    const handleSearch = async (e) => {
        e.preventDefault();

        if (!searchQuery.trim()) {
            setSearchResults([]);
            return;
        }

        try {
            setError("");
            setMessage("");

            const results = await searchUsers(searchQuery);
            setSearchResults(results);
        } catch (err) {
            setError(
                err.response?.data || "Greska prilikom pretrage korisnika"
            );
        }
    };

    const handleSendRequest = async (userId) => {
        try {
            await sendFriendRequest(userId);

            setMessage("Zahtev za prijateljstvo je uspesno poslat");
            setSearchResults(prev =>
                prev.filter(user => user.id !== userId)
            );

            await loadData();
        } catch (err) {
            setError(
                err.response?.data || "Nije moguce poslati zahtev"
            );
        }
    };

    const handleAcceptRequest = async (senderId) => {
        try {
            await acceptFriendRequest(senderId);
            setMessage("Zahtev je prihvacen");
            await loadData();
        } catch (err) {
            setError(
                err.response?.data || "Nije moguce prihvatiti zahtev"
            );
        }
    };

    const handleRejectRequest = async (senderId) => {
        try {
            await rejectFriendRequest(senderId);
            setMessage("Zahtev je odbijen");
            await loadData();
        } catch (err) {
            setError(
                err.response?.data || "Nije moguce odbiti zahtev"
            );
        }
    };

    const handleCancelRequest = async (receiverId) => {
        try {
            await cancelFriendRequest(receiverId);
            setMessage("Poslati zahtev je otkazan");
            await loadData();
        } catch (err) {
            setError(
                err.response?.data || "Nije moguce otkazati zahtev"
            );
        }
    };

    const handleRemoveFriend = async (friendId) => {
        if (!window.confirm("Da li sigurno zelis da uklonis ovog prijatelja?")) {
            return;
        }

        try {
            await removeFriend(friendId);
            setMessage("Prijatelj je uklonjen");
            setSelectedUser(null);
            setMutualFriends([]);
            await loadData();
        } catch (err) {
            setError(
                err.response?.data || "Nije moguce ukloniti prijatelja"
            );
        }
    };

    const handleShowMutualFriends = async (user) => {
        try {
            setError("");

            const result = await getMutualFriends(user.id);

            setSelectedUser(user);
            setMutualFriends(result);
        } catch (err) {
            setError(
                err.response?.data || "Greska prilikom ucitavanja zajednickih prijatelja"
            );
        }
    };

    const isFriend = (userId) => friends.some(friend => friend.id === userId);

    const hasSentRequest = (userId) => sentRequests.some(user => user.id === userId);

    const hasReceivedRequest = (userId) => receivedRequests.some(user => user.id === userId);

    return (
        <div className="friends-page">
            <header className="page-header">
                <button
                    className="back-button"
                    onClick={() => navigate("/dashboard")}
                >
                    Nazad na pocetnu
                </button>
            </header>

            <main className="friends-content">
                 <div className="songs-intro">
                    <h2>Prijatelji</h2>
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
                    <>
                        {/* PRETRAGA KORISNIKA */}
                        <section className="friends-section">
                            <h2>Pronađi korisnike</h2>

                            <form
                                className="friends-search-form"
                                onSubmit={handleSearch}
                            >
                                <input
                                    type="text"
                                    placeholder="Unesi korisnicko ime..."
                                    value={searchQuery}
                                    onChange={(e) =>
                                        setSearchQuery(e.target.value)
                                    }
                                />

                                <button type="submit">
                                    Pretraži
                                </button>
                            </form>

                            <div className="friends-list">
                                {searchResults.map(user => (
                                    <div
                                        className="friend-item"
                                        key={user.id}
                                    >
                                        <div className="friend-info">
                                            <h3>{user.username}</h3>
                                            <p>{user.email}</p>
                                        </div>

                                        {isFriend(user.id) ? (
                                            <span>Vec ste prijatelji</span>
                                        ) : hasSentRequest(user.id) ? (
                                            <span>Zahtev je poslat</span>
                                        ) : hasReceivedRequest(user.id) ? (
                                            <span>Ovaj korisnik vam je poslao zahtev</span>
                                        ) : (
                                            <button
                                                onClick={() =>
                                                    handleSendRequest(user.id)
                                                }
                                            >
                                                Dodaj prijatelja
                                            </button>
                                        )}
                                    </div>
                                ))}

                                {searchResults.length === 0 && (
                                    <p className="friends-empty">
                                        Unesi korisnicko ime za pretragu
                                    </p>
                                )}
                            </div>
                        </section>

                        {/* PRIMLJENI ZAHTEVI */}
                        <section className="friends-section">
                            <h2>
                                Primljeni zahtevi ({receivedRequests.length})
                            </h2>

                            <div className="friends-list">
                                {receivedRequests.map(user => (
                                    <div
                                        className="friend-item"
                                        key={user.id}
                                    >
                                        <div className="friend-info">
                                            <h3>{user.username}</h3>
                                            <p>{user.email}</p>
                                        </div>

                                        <div className="friend-actions">
                                            <button
                                                onClick={() =>
                                                    handleAcceptRequest(user.id)
                                                }
                                            >
                                                Prihvati
                                            </button>

                                            <button
                                                onClick={() =>
                                                    handleRejectRequest(user.id)
                                                }
                                            >
                                                Odbij
                                            </button>
                                        </div>
                                    </div>
                                ))}

                                {receivedRequests.length === 0 && (
                                    <p className="friends-empty">
                                        Nema primljenih zahteva
                                    </p>
                                )}
                            </div>
                        </section>

                        {/* POSLATI ZAHTEVI */}
                        <section className="friends-section">
                            <h2>
                                Poslati zahtevi ({sentRequests.length})
                            </h2>

                            <div className="friends-list">
                                {sentRequests.map(user => (
                                    <div
                                        className="friend-item"
                                        key={user.id}
                                    >
                                        <div className="friend-info">
                                            <h3>{user.username}</h3>
                                            <p>{user.email}</p>
                                        </div>

                                        <button
                                            onClick={() =>
                                                handleCancelRequest(user.id)
                                            }
                                        >
                                            Otkazi zahtev
                                        </button>
                                    </div>
                                ))}

                                {sentRequests.length === 0 && (
                                    <p className="friends-empty">
                                        Nema poslatih zahteva
                                    </p>
                                )}
                            </div>
                        </section>

                        {/* PRIJATELJI */}
                        <section className="friends-section">
                            <h2>
                                Moji prijatelji ({friends.length})
                            </h2>

                            <div className="friends-list">
                                {friends.map(user => (
                                    <div
                                        className="friend-item"
                                        key={user.id}
                                    >
                                        <div className="friend-info">
                                            <h3>{user.username}</h3>
                                            <p>{user.email}</p>
                                        </div>

                                        <div className="friend-actions">
                                            <button
                                                onClick={() =>
                                                    handleShowMutualFriends(user)
                                                }
                                            >
                                                Zajednicki prijatelji
                                            </button>

                                            <button
                                                onClick={() =>
                                                    handleRemoveFriend(user.id)
                                                }
                                            >
                                                Ukloni
                                            </button>
                                        </div>
                                    </div>
                                ))}

                                {friends.length === 0 && (
                                    <p className="friends-empty">
                                        Jos uvek nemas prijatelja
                                    </p>
                                )}
                            </div>
                        </section>

                        {/* ZAJEDNIČKI PRIJATELJI */}
                        {selectedUser && (
                            <section className="friends-section">
                                <h2>
                                    Zajednicki prijatelji sa {selectedUser.username}
                                </h2>

                                <div className="friends-list">
                                    {mutualFriends.map(user => (
                                        <div
                                            className="friend-item"
                                            key={user.id}
                                        >
                                            <div className="friend-info">
                                                <h3>{user.username}</h3>
                                                <p>{user.email}</p>
                                            </div>
                                        </div>
                                    ))}

                                    {mutualFriends.length === 0 && (
                                        <p className="friends-empty">
                                            Nemate zajednickih prijatelja
                                        </p>
                                    )}
                                </div>
                            </section>
                        )}

                        {/* PREPORUKE */}
                        <section className="friends-section">
                            <h2>Preporučeni prijatelji</h2>

                            <div className="friends-list">
                                {recommendations.map(user => (
                                    <div
                                        className="friend-item"
                                        key={user.id}
                                    >
                                        <div className="friend-info">
                                            <h3>{user.username}</h3>
                                            <p>{user.email}</p>

                                            {user.mutualFriendsCount > 0 && (
                                                <p className="recommendation-reason">
                                                    Zajednicki prijatelji: {formatNames(user.mutualFriendNames, user.mutualFriendsCount)}
                                                </p>
                                            )}

                                            {user.sharedArtistsCount > 0 && (
                                                <p className="recommendation-reason">
                                                    Zajednicki izvodjaci: {formatNames(user.sharedArtistNames, user.sharedArtistsCount)}
                                                </p>
                                            )}

                                            {user.sharedSongs > 0 && (
                                                <p className="recommendation-reason">
                                                    Broj zajednickih pesama: {user.sharedSongs}
                                                </p>
                                            )}
                                           
                                        </div>
                                        <div className="friend-actions">
                                            <span className="recommendation-score">
                                                Skor : {user.score}
                                            </span>

                                        {isFriend(user.id) ? (
                                            <span>Vec ste prijatelji</span>
                                        ) : hasSentRequest(user.id) ? (
                                            <span>Zahtev je poslat</span>
                                        ) : (
                                            <button
                                                onClick={() =>
                                                    handleSendRequest(user.id)
                                                }
                                            >
                                                Dodaj prijatelja
                                            </button>
                                        )}
                                    </div>
                                    </div>
                                ))}

                                {recommendations.length === 0 && (
                                    <p className="friends-empty">
                                        Trenutno nema preporuka
                                    </p>
                                )}
                            </div>
                        </section>
                    </>
                )}
            </main>
        </div>
    );
}

export default Friends;