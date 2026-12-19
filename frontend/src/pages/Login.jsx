import { useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import { loginUser } from "../services/userService";

function Login() {
    const navigate = useNavigate();

    const [formData, setFormData] = useState({
        username: "",
        password: "",
    });

    const [error, setError] = useState("");
    const [loading, setLoading] = useState(false);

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
        setLoading(true);

        try {
            const data = await loginUser(formData);

            //cuvamo jwt token i podatke korisnika
            localStorage.setItem("token", data.token);
            localStorage.setItem("user", JSON.stringify(data.user));

            // prelazak na pocetnu stranicu
            navigate("/dashboard");
        } catch (err) {
            setError(
                err.response?.data?.message ||
                "Login nije uspeo. Proveri korisnicko ime i lozinku"
            );
        } finally {
            setLoading(false);
        }
    };

    return (
        <div className="login-container">
            <div className="login-card">
                <h1>Music Tracker</h1>
                <p>Prijavi se na svoj nalog</p>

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

                    <button type="submit" disabled={loading}>
                        {loading ? "Prijavljivanje..." : "Login"}
                    </button>
                </form>

                <p className="register-link">
                    Nemaš nalog? <Link to="/register">Registruj se</Link>
                </p>
            </div>
        </div>
    );
}

export default Login;