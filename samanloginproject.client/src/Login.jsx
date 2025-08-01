import React, { useState } from "react";
import { useNavigate } from "react-router-dom";

function Login() {
    const [username, setUsername] = useState("");
    const [password, setPassword] = useState("");
    const [error, setError] = useState("");
    const navigate = useNavigate();

    const handleSubmit = async (e) => {
        e.preventDefault();

        const response = await fetch("https://localhost:7298/api/auth/login", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ username, password }),
        });

        const data = await response.json();

        if (response.ok) {
            localStorage.setItem("token", data.token);
            setError("");
            navigate("/");
        } else {
            setError(data.message);
        }
    };

    const handleRegister = () => {
        navigate("/register");
    };

    return (
        <div>
            <h2>Login</h2>
            <form onSubmit={handleSubmit}>
                <input
                    value={username}
                    onChange={(e) => setUsername(e.target.value)}
                    placeholder="نام کاربری"
                /><br />
                <input
                    type="password"
                    value={password}
                    onChange={(e) => setPassword(e.target.value)}
                    placeholder="گذرواژه"
                /><br />
              {/*  <button type="submit">Login</button>*/}
            </form>
            <button onClick={handleRegister} style={{ padding: "10px", width: "50%", marginTop: "15px" }} >ثبت‌نام</button>
            <button onClick={handleSubmit} style={{ padding: "10px", width: "50%", marginTop: "15px" }} >ورود</button>
            {error && <p style={{ color: "red" }}>{error}</p>}
        </div>
    );
}

export default Login;