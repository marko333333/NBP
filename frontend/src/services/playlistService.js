import api from "./api";

export const getUserPlaylists = async (userId) => {
    const response = await api.get(`/playlists/user/${userId}`);
    return response.data;
};

export const createPlaylist = async (name) => {
    const response = await api.post("/playlists", { name });
    return response.data;
};

export const getPlaylistSongs = async (playlistId) => {
    const response = await api.get(`/playlists/${playlistId}/songs`);
    return response.data;
};