import api from "./api";

export const getSongRecommendations = async (limit = 10) =>
{
    const response = await api.get("/recommendations/songs",{
        params: {limit}
    });
    return response.data;
}