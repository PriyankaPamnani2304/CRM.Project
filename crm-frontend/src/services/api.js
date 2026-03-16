import axios from "axios";
import router from "@/router";
import store from "@/store"; 
import { createToastInterface } from "vue-toastification";

const toast = createToastInterface();   // create global toast instance

const api = axios.create({
  baseURL: "https://localhost:7053/api",
});

api.interceptors.request.use((config) => {
  const token = localStorage.getItem("token");

  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }

  return config;
});

let isRedirecting = false;

api.interceptors.response.use(
  (response) => response,

  (error) => {
    const originalRequest = error.config;

    if (
      error.response?.status === 401 &&
      !originalRequest.url.includes("/auth/login") &&
      !isRedirecting
    ) {
      isRedirecting = true;

     store.commit("logout");          // reactive
      localStorage.removeItem("token"); // optional, keeps storage clean
      toast.error("Session expired! Please login again.");

      // Delay so toast is visible
      setTimeout(() => {
        router.replace("/login");
        isRedirecting = false; // allow future redirects
      }, 1000);
    }

    return Promise.reject(error);
  }
);

export default api;