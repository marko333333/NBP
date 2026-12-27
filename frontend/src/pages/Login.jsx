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
            sessionStorage.setItem("token", data.token);
            sessionStorage.setItem("user", JSON.stringify(data.user));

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
        <div className="auth-page">
            <div className="auth-container">
                <p>Prijavi se na svoj nalog</p>

                <form className="auth-form" onSubmit={handleSubmit}>
                    <div className="form-group">
                        <label htmlFor="username">Korisnicko ime</label>
                        <input
                            type="text"
                            id="username"
                            name="username"
                            value={formData.username}
                            onChange={handleChange}
                            placeholder="Unesi korisnicko ime"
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

                    {error && <p className="auth-message">{error}</p>}

                    <button className="auth-button" type="submit" disabled={loading}>
                        {loading ? "Prijavljivanje..." : "Login"}
                    </button>
                </form>

                <p className="auth-link">
                    Nemas nalog? <Link to="/register">Registruj se</Link>
                </p>
            </div>
        </div>
    );
}

export default Login;