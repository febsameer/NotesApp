import { useState } from "react";
import UserLogin from "./components/UserLogin";
import NotesList from "./components/NotesList";

export default function App() {
  const [user, setUser] = useState(null);

  return (
    <div>
      {!user ? (
        <UserLogin onUserLoaded={setUser} />
      ) : (
        <NotesList user={user} />
      )}
    </div>
  );
}
