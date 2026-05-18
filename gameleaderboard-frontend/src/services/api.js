import axios from 'axios';

//for local
const BASE_URL = 'https://gameleaderboardplatform-production.up.railway.app/api';
//for production
//const BASE_URL = import.meta.env.VITE_API_URL;

const api = axios.create({
    baseURL: BASE_URL
});

api.interceptors.request.use((config)=>{
    const token = localStorage.getItem('token');
    if(token){
        config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
});

export const register = (username, email, password) => api.post('/auth/register', { username, email, password });
export const login = (email, password) => api.post('/auth/login', { email, password });
export const getLevels = () => api.get('/levels');
export const submitScore = (levelId, timeSeconds, deaths, score) => api.post('/scores', { levelId, timeSeconds, deaths, score });
export const getLeaderboard = (levelId, sortBy = 'time', page = 1, pageSize = 20) => api.get(`/leaderboard/${levelId}`, { params: { sortBy, page, pageSize } });
export const getProfile = (playerId) => api.get(`/players/${playerId}`);
export const getMyProfile = () => api.get('/players/me');
