import axios from 'axios';

const api = axios.create({
    baseURL: 'http://localhost:5034/api',
    headers: { 'Content-Type': 'application/json' },
});

export default api;

//import { getToken, clearSession } from './authStorage';

//axiosInstance.interceptors.request.use((config) => {
//    const token = getToken();
//    if (token) config.headers.Authorization = `Bearer ${token}`;
//    return config;
//});

//axiosInstance.interceptors.response.use(
//    (res) => res,
//    (err) => {
//        // token expired or invalid -> log out (but not for failed login/register attempts)
//        if (err.response?.status === 401 && !err.config?.url?.includes('/auth/')) {
//            clearSession();
//            window.dispatchEvent(new Event('auth:logout'));
//        }
//        return Promise.reject(err);
//    }
//);
