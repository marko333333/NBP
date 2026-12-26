import api from "./api";

export const getArtists = async () => {
    const response = await api.get("/artists");
    return response.data;
};

export const deleteArtist = async (id) => {
    const response = await api.delete(`/artists/${id}`);
    return response.data;
};