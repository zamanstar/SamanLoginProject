import React, { useState } from "react";
import { useNavigate } from "react-router-dom";

const Register = () => {
    const navigate = useNavigate();
    const [form, setForm] = useState({
        username: "",
        password: "",
        email: "",
        address: "",
        firstName: "",
        lastName: "",
    });

    const [error, setError] = useState("");

    const handleChange = (e) => {
        setForm({ ...form, [e.target.name]: e.target.value });
    };

    const handleSubmit = async (e) => {
        e.preventDefault();

        setError("");

        try {
            const res = await fetch("https://localhost:7298/api/auth/register", {
                method: "POST",
                headers: {
                    "Content-Type": "application/json",
                },
                body: JSON.stringify(form),
            });

            if (res.ok) {
                alert("ثبت‌نام موفق بود!");
                navigate("/login");
            } else {
                const data = await res.json();
                setError(data.message || "خطا در ثبت‌نام");
            }
        } catch (err) {
            setError("خطای شبکه یا سرور");
        }
    };

    return (
        <div style={styles.container}>
            <h2 style={styles.title}>ثبت‌نام</h2>
            <form onSubmit={handleSubmit} style={styles.form}>
                <input
                    type="text"
                    name="username"
                    placeholder="نام کاربری"
                    value={form.username}
                    onChange={handleChange}
                    style={styles.input}
                    required
                />
                <input
                    type="password"
                    name="password"
                    placeholder="رمز عبور"
                    value={form.password}
                    onChange={handleChange}
                    style={styles.input}
                    required
                />
                <input
                    type="email"
                    name="email"
                    placeholder="ایمیل"
                    value={form.email}
                    onChange={handleChange}
                    style={styles.input}
                />
                <input
                    type="text"
                    name="firstName"
                    placeholder="نام"
                    value={form.firstName}
                    onChange={handleChange}
                    style={styles.input}
                />
                <input
                    type="text"
                    name="lastName"
                    placeholder="نام خانوادگی"
                    value={form.lastName}
                    onChange={handleChange}
                    style={styles.input}
                />
                <input
                    type="text"
                    name="address"
                    placeholder="آدرس"
                    value={form.address}
                    onChange={handleChange}
                    style={styles.input}
                />
                <button type="submit" style={styles.button}>ثبت‌نام</button>
                {error && <p style={styles.error}>{error}</p>}
            </form>
        </div>
    );
};

const styles = {
    title: {
        textAlign: "center",
        marginBottom: "20px"
    },
    form: {
        display: "flex",
        flexDirection: "column"
    },
    input: {
        marginBottom: "15px",
        padding: "10px",
        fontSize: "16px",
        borderRadius: "6px",
        border: "1px solid #ccc"
    },
    button: {
        padding: "12px",
        fontSize: "16px",
        backgroundColor: "black",
        color: "white",
        border: "none",
        borderRadius: "6px",
        cursor: "pointer"
    },
    error: {
        color: "red",
        marginTop: "10px",
        textAlign: "center"
    }
};

export default Register;
