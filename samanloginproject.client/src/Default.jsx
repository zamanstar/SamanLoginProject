import React, { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";

const Default = () => {
    const [user, setUser] = useState(null);
    const navigate = useNavigate();

    useEffect(() => {
        const token = localStorage.getItem("token");
    
        if (!token) {
            navigate("/login");
            return;
        }
      
        fetch("https://localhost:7298/api/Auth/profile", {
            method: "GET",
            headers: {
                Authorization: `Bearer ${token}`,
            },
        })
            .then(async (res) => {
                if (res.ok) {
                    const data = await res.json();
                    setUser(data);
                }
                else if (res.status === 401 || res.status === 403) {
               
                    localStorage.removeItem("token");
                    navigate("/login");
                }
                else {
                    console.error("Unexpected error:", res.status);
                }
            })
            .catch((err) => {
                console.error("Error fetching user:", err);
                alert("remove");
                localStorage.removeItem("token");
                navigate("/login");
            });
    }, [navigate]);

    const handleLogout = () => {
        localStorage.removeItem("token");
        navigate("/login");
    };

    const handleRegister = () => {
        navigate("/register");
    };

    return (
        <div style={{ padding: 20 }}>
            <h2>خوش آمدید</h2>

            {user ? (
                <div>
                    <p><strong>نام کاربری:</strong> {user.username}</p>
                    <p><strong>ایمیل:</strong> {user.email}</p>
                </div>
            ) : (
                <p>در حال دریافت اطلاعات...</p>
            )}

            <button onClick={handleRegister}>ثبت‌نام</button>
            <button onClick={handleLogout} style={{ marginLeft: 10 }}>خروج</button>
        </div>
    );
};

export default Default;
