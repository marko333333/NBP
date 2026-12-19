import api from "./api"

// preuzimanje korisnika po ID-u
export const getUserById = async (id) => {
    const response = await api.get(`/users/${id}`);
    return response.data;
};

// registracija korisnika
export const registerUser = async (userData) => {
    const response = await api.post("/users/register", userData);
    return response.data;
};

// prijavljivanje korisnika
export const loginUser = async (loginData) => {
    const response = await api.post("/users/login", loginData);
    return response.data;
};

// izmena korisnickog profila
export const updateUserProfile = async (id, profileData) => {
    const response = await api.put(`/users/${id}/profile`, profileData);
    return response.data;
};

// promena lozinke
export const updateUserPassword = async (id, newPassword) => {
    const response = await api.put(`/users/${id}/password`, {
        newPassword
    });

    return response.data;
};

// brisanje korisnika
export const deleteUser = async (id) => {
    const response = await api.delete(`/users/${id}`);
    return response.data;
};