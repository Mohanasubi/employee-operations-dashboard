// src/utils/request.js
import axios from "axios";

const api = axios.create({
  baseURL: "https://localhost:7192/api",
  headers: {
    "Content-Type": "application/json"
  },
  // you can set timeout, interceptors etc here
  timeout: 15000
});

export default api;
