import { useState } from "react";
import api from "../api";

export default function UserLogin({ onUserLoaded }) {
  const [name, setName] = useState("");
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");

  async function handleSubmit(e) {
    e.preventDefault();
    if (!name.trim()) return;

    setLoading(true);
    setError("");

    try {

      const res = await api.get("/Users");
      const existing = res.data.find(u => u.name.toLowerCase() === name.toLowerCase());

      if (existing) {
        onUserLoaded(existing);
      } else {

        const createRes = await api.post("/Users", { name, email: null });
        onUserLoaded(createRes.data);
      }
    } catch (err) {
      console.error(err);
      setError("Unable to connect to server");
    } finally {
      setLoading(false);
    }
  }

  return (
    <div className="container mt-5">
      <div className="card shadow-sm p-4">
        <h4 className="mb-3 text-center">Enter Your Name</h4>
        <form onSubmit={handleSubmit}>
          <div className="input-group">
            <input
              type="text"
              className="form-control"
              placeholder="Your name..."
              value={name}
              onChange={(e) => setName(e.target.value)}
            />
            <button className="btn btn-primary" disabled={loading}>
              {loading ? "Please wait..." : "Continue"}
            </button>
          </div>
        </form>
        {error && <div className="text-danger mt-3 text-center">{error}</div>}
      </div>
    </div>
  );
}
