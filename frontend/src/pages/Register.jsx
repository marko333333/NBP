import { useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import { registerUser } from "../services/userService";

function Register() {
    const navigate = useNavigate();

    const [formData, setFormData] = useState({
        username: "",
        email: "",
        password: "",
    });

    const [error, setError] = useState("");
    const [loading, setLoading] = useState(false);
    const [success, setSuccess] = useState("");

    const handleChange = (e) => {
        const { name, value } = e.target;

        setFormData({
            ...formData,
            [name]: value,
        });
    };

    const handleSubmit = async (e) => {
        e.preventDefault();
        setError("");
        setSuccess("");
        setLoading(true);

        try {
            await registerUser(formData);

            setSuccess("Registracija je uspešna! Sada možeš da se prijaviš.");

            setTimeout(() => {
                navigate("/login");
            }, 1500);
        } catch (err) {
           console.log("Registration error:", err);
    console.log("Response status:", err.response?.status);
    console.log("Response data:", err.response?.data);

    setError(
        err.response?.data?.message ||
        err.response?.data?.title ||
        "Registracija nije uspela. Proveri konzolu."
    );
        } finally {
            setLoading(false);
        }
    };
    return (
        <div className="login-container">
            <div className="login-card">
                <h1>Music Tracker</h1>
                <p>Kreiraj svoj nalog</p>

                <form onSubmit={handleSubmit}>
                    <div className="form-group">
                        <label htmlFor="username">Korisničko ime</label>
                        <input
                            type="text"
                            id="username"
                            name="username"
                            value={formData.username}
                            onChange={handleChange}
                            placeholder="Unesi korisničko ime"
                            required
                        />
                    </div>

                    <div className="form-group">
                        <label htmlFor="email">Email</label>
                        <input
                            type="email"
                            id="email"
                            name="email"
                            value={formData.email}
                            onChange={handleChange}
                            placeholder="Unesi email adresu"
                            required
                        />
                    </div>

                    <div className="form-group">
                        <label htmlFor="password">Lozinka</label>
                        <input
                            type="password"
                            id="password"
                            name="password"
                            value={formData.password}
                            onChange={handleChange}
                            placeholder="Unesi lozinku"
                            required
                        />
                    </div>

                    {error && <p className="error-message">{error}</p>}
                    {success && <p className="success-message">{success}</p>}

                    <button type="submit" disabled={loading}>
                        {loading ? "Registracija..." : "Registruj se"}
                    </button>
                </form>

                <p className="register-link">
                    Već imaš nalog? <Link to="/login">Prijavi se</Link>
                </p>
            </div>
        </div>
    );
}

export default Register;