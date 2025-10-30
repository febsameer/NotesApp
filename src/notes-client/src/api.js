import axios from "axios";

const api = axios.create({
  baseURL: "http://localhost:5092/api", // adjust to your backend port
});

export default api;