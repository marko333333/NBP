import api from "./api";

//pretraga korisnika
export const searchUsers = async (query) => {
    const response = await api.get("/users/search", {
        params: { query }
    });

    return response.data;
};

//slanje zahteva za prijateljstvo
export const sendFriendRequest = async (receiverId) => {
    const response = await api.post("/friendships/requests", {
        receiverId
    });

    return response.data;
};

//primljeni zahtevi
export const getReceivedRequests = async () => {
    const response = await api.get("/friendships/requests/received");
    return response.data;
};

//poslati zahtevi
export const getSentRequests = async () => {
    const response = await api.get("/friendships/requests/sent");
    return response.data;
};

//prihvatanje zahteva
export const acceptFriendRequest = async (senderId) => {
    const response = await api.post(
        `/friendships/requests/${senderId}/accept`
    );

    return response.data;
};

//odbijanje zahteva
export const rejectFriendRequest = async (senderId) => {
    const response = await api.delete(
        `/friendships/requests/${senderId}`
    );

    return response.data;
};

//otkazivanje poslatog zahteva
export const cancelFriendRequest = async (receiverId) => {
    const response = await api.delete(
        `/friendships/requests/sent/${receiverId}`
    );

    return response.data;
};

//lista prijatelja
export const getFriends = async () => {
    const response = await api.get("/friendships/friends");
    return response.data;
};

//uklanjanje prijatelja
export const removeFriend = async (friendId) => {
    const response = await api.delete(
        `/friendships/friends/${friendId}`
    );

    return response.data;
};

//zajednicki prijatelji
export const getMutualFriends = async (otherUserId) => {
    const response = await api.get(
        `/friendships/mutual/${otherUserId}`
    );

    return response.data;
};

//preporuceni prijatelji
export const getFriendRecommendations = async (limit = 10) => {
    const response = await api.get("/friendships/recommendations", {
        params: {limit}
    });
    return response.data;
};