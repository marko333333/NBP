import api from "./api";

export const searchSongs=async (query)=>{
    const response=await api.get("/songs/search", {
        params: {q:query}
    });
    return response.data;
};

export const getSongs = async () => {
    const response = await api.get("/songs");
    return response.data;
};

export const importSong = async (deezerId) => {
    const response = await api.post("/songs/import", {
        deezerId,
    });

    return response.data;
};