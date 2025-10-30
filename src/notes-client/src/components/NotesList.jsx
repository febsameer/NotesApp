import { useEffect, useState } from "react";
import api from "../api";

export default function NotesList({ user }) {
    const [notes, setNotes] = useState([]);
    const [title, setTitle] = useState("");
    const [content, setContent] = useState("");
    const [priority, setPriority] = useState(0);
    const [editingId, setEditingId] = useState(null);

    async function loadNotes() {
        const res = await api.get(`/Notes/by-user/${user.id}`);
        setNotes(res.data);
    }

    async function addNote(e) {
        e.preventDefault();
        if (!title.trim() || !content.trim()) return;

        if (editingId) {
            // update
            await api.put(`/Notes/${editingId}`, {
                title,
                content,
                priority,
                userId: user.id,
            });
            setEditingId(null);
        } else {
            // create
            await api.post("/Notes", { title, content, priority, userId: user.id });
        }

        setTitle("");
        setContent("");
        setPriority(0);
        await loadNotes();
    }

    async function editNote(note) {
        setEditingId(note.id);
        setTitle(note.title);
        setContent(note.content);
        setPriority(note.priority);
    }

    async function deleteNote(id) {
        if (!window.confirm("Are you sure you want to delete this note?")) return;
        await api.delete(`/Notes/${id}`);
        await loadNotes();
    }

    useEffect(() => {
        loadNotes();
    }, []);

    return (
        <div className="container mt-5">
            <h4 className="mb-4">Welcome, {user.name}</h4>

            <div className="row">
                <div className="col-md-4 mb-4">
                    <div className="card shadow-sm p-3">
                        <h5 className="mb-3">{editingId ? "Edit Note" : "Add Note"}</h5>
                        <form onSubmit={addNote}>
                            <div className="mb-3">
                                <label className="form-label fw-semibold">Title</label>
                                <input
                                    className="form-control"
                                    placeholder="Enter title..."
                                    value={title}
                                    onChange={(e) => setTitle(e.target.value)}
                                />
                            </div>

                            <div className="mb-3">
                                <label className="form-label fw-semibold">Content</label>
                                <textarea
                                    className="form-control"
                                    rows={4}
                                    placeholder="Write your note..."
                                    value={content}
                                    onChange={(e) => setContent(e.target.value)}
                                ></textarea>
                            </div>

                            <div className="mb-3">
                                <label className="form-label fw-semibold">Priority</label>
                                <select
                                    className="form-select"
                                    value={priority}
                                    onChange={(e) => setPriority(parseInt(e.target.value))}
                                >
                                    <option value={0}>Low</option>
                                    <option value={1}>Medium</option>
                                    <option value={2}>High</option>
                                </select>
                            </div>

                            <button className="btn btn-success w-100">
                                {editingId ? "Update Note" : "Add Note"}
                            </button>
                        </form>
                    </div>
                </div>
                <div className="col-md-8">
                    <div className="card shadow-sm p-3">
                        <h5 className="mb-3">Your Notes</h5>
                        <table className="table table-hover align-middle">
                            <thead className="table-light">
                                <tr>
                                    <th>Title</th>
                                    <th>Content</th>
                                    <th>Priority</th>
                                    <th>Actions</th>
                                </tr>
                            </thead>
                            <tbody>
                                {notes.map((n) => {
                                    let rowClass = "";
                                    if (n.priority === 0) rowClass = "table-success";
                                    else if (n.priority === 1) rowClass = "table-warning";
                                    else if (n.priority === 2) rowClass = "table-danger";

                                    return (
                                        <tr key={n.id} className={rowClass}>
                                            <td>{n.title}</td>
                                            <td>{n.content}</td>
                                            <td>
                                                {n.priority === 0
                                                    ? "Low"
                                                    : n.priority === 1
                                                        ? "Medium"
                                                        : "High"}
                                            </td>
                                            <td>
                                                <button
                                                    className="btn btn-sm btn-outline-primary me-2"
                                                    onClick={() => editNote(n)}
                                                >
                                                    Edit
                                                </button>
                                                <button
                                                    className="btn btn-sm btn-outline-danger"
                                                    onClick={() => deleteNote(n.id)}
                                                >
                                                    Delete
                                                </button>
                                            </td>
                                        </tr>
                                    );
                                })}
                            </tbody>
                        </table>
                    </div>
                </div>
            </div>
        </div>
    );
}
