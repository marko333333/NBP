import api from "./api";

export const getArtistListeningStats = async () => {
    const response = await api.get("/listens/artists");
    return response.data;
};

export const recordListen = async (songId) => {
    const response = await api.post("/listens", { songId });
    return response.data;
};

export const getTopSongs = async (userId) => {
    const response = await api.get(`/users/${userId}/top/songs`);
    return response.data;
};

export const getTopArtists = async (userId) => {
    const response = await api.get(`/users/${userId}/top/artists`);
    return response.data;
};

export const getGlobalTopSongs = async () => {
    const response = await api.get("/rankings/songs?count=5");
    return response.data;
};

export const getGlobalTopArtists = async () => {
    const response = await api.get("/rankings/artists?count=5");
    return response.data;
};