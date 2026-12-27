import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import { getUserById, updateUserProfile,updateUserPassword,deleteUser } from "../services/userService";

function Profile() {
    const navigate = useNavigate();

    const [user, setUser] = useState(null);
    const [username, setUsername] = useState("");
    const [email, setEmail] = useState("");
    const [loading, setLoading] = useState(true);
    const [saving, setSaving] = useState(false);
    const [error, setError] = useState("");
    const [message, setMessage] = useState("");
    const [newPassword, setNewPassword] = useState("");
    const [savingPassword, setSavingPassword] = useState(false);
    const [passwordError, setPasswordError] = useState("");
    const [passwordMessage, setPasswordMessage] = useState("");
    const [deleting, setDeleting] = useState(false);


    const handleDeleteAccount = async () => {
        const confirmed = window.confirm(
            "Da li sigurno zelis da obrises svoj nalog? Ova akcija se ne moze ponistiti."
        );

        if (!confirmed) return;

        try {
            setDeleting(true);
            setError("");

            await deleteUser(user.id);

            sessionStorage.removeItem("token");
            sessionStorage.removeItem("user");

            navigate("/register");
        } catch (err) {
            console.error("Greska pri brisanju naloga:", err);
            setError("Nije moguce obrisati nalog");
        } finally{
            setDeleting(false);
        }
    };

    const handlePasswordChange = async (e) => {
        e.preventDefault();

        setPasswordError("");
        setPasswordMessage("");

        try {
            setSavingPassword(true);

            await updateUserPassword(user.id, newPassword);

            setNewPassword("");
            setPasswordMessage("Lozinka je uspesno promenjena.");
        } catch (err) {
            console.error("Greska pri promeni lozinke:", err);
            setPasswordError("Nije moguce promeniti lozinku.");
        } finally {
            setSavingPassword(false);
        }
    };

    useEffect(() => {
        const loadUser = async () => {
            try {
                const storedUser = JSON.parse(
                    sessionStorage.getItem("user") || "null"
                );

                if (!storedUser) {
                    navigate("/login");
                    return;
                }

                const userData = await getUserById(storedUser.id);

                setUser(userData);
                setUsername(userData.username);
                setEmail(userData.email);
            } catch (err) {
                console.error("Greska pri ucitavanju profila:", err);
                setError("Nije moguce ucitati podatke korisnika.");
            } finally {
                setLoading(false);
            }
        };

        loadUser();
    }, [navigate]);

    const handleSave = async (e) => {
        e.preventDefault();

        setError("");
        setMessage("");

        try {
            setSaving(true);

            const updatedUser = await updateUserProfile(user.id, {
                username,
                email
            });

            setUser(updatedUser);

            const storedUser = JSON.parse(
                sessionStorage.getItem("user") || "null"
            );

            sessionStorage.setItem(
                "user",
                JSON.stringify({
                    ...storedUser,
                    ...updatedUser
                })
            );

            setMessage("Podaci profila su uspesno azurirani.");
        } catch (err) {
            console.error("Greska pri izmeni profila:", err);
            setError(
                err.response?.data ||
                "Nije moguce azurirati profil. Proveri korisnicko ime i email."
            );
        } finally {
            setSaving(false);
        }
    };

    if (loading) {
        return <p>Ucitavanje profila...</p>;
    }

    return (
        <div className="profile-page">
            <header className="page-header">
                <button
                    className="back-button"
                    onClick={() => navigate("/dashboard")}
                >
                    Nazad na pocetnu
                </button>

                <h1>Moj nalog</h1>
            </header>

            <main className="profile-content">
                <section className="profile-section">
                    <h2>Podaci o nalogu</h2>

                    <form onSubmit={handleSave}>
                        <label>Korisnicko ime</label>
                        <input
                            type="text"
                            value={username}
                            onChange={(e) => setUsername(e.target.value)}
                            required
                        />

                        <label>Email adresa</label>
                        <input
                            type="email"
                            value={email}
                            onChange={(e) => setEmail(e.target.value)}
                            required
                        />

                        <button type="submit" disabled={saving}>
                            {saving ? "Cuvanje..." : "Sacuvaj izmene"}
                        </button>
                    </form>

                    {error && <p className="profile-error">{error}</p>}
                    {message && <p className="profile-message">{message}</p>}
                </section>

                <section className="profile-section">
                    <h2>Promena lozinke</h2>

                    <form onSubmit={handlePasswordChange}>
                        <label>Nova lozinka</label>

                        <input
                            type="password"
                            value={newPassword}
                            onChange={(e) => setNewPassword(e.target.value)}
                            placeholder="Unesi novu lozinku"
                            required
                        />

                        <button type="submit" disabled={savingPassword}>
                            {savingPassword ? "Menjanje..." : "Promeni lozinku"}
                        </button>
                    </form>
                     {passwordError && (
                        <p className="profile-error">{passwordError}</p>)}

                    {passwordMessage && (
                        <p className="profile-message">{passwordMessage}</p>
                    )}
                </section>
                <section className="profile-section">
                    <h2>Brisanje naloga</h2>
                    <p>
                        Brisanjem naloga trajno gubis pristup svom profilu.
                    </p>

                    <button
                        type="button"
                        onClick={handleDeleteAccount}
                        className="profile-delete-button"
                        disabled={deleting}
                    >
                        {deleting ? "Brisanje..." : "Obrisi nalog"}
                    </button>
                </section>
            </main>
        </div>
    );
}

export default Profile;