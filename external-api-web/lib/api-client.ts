const API_BASE_URL = process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5105/api';

const getToken = () => {
  if (typeof window !== 'undefined') {
    const cookie = document.cookie.split('; ').find(row => row.startsWith('token='));
    return cookie ? cookie.split('=')[1] : null;
  }
  return null;
};

export const apiClient = {
  async get(endpoint: string) {
    const headers: HeadersInit = {};
    const token = getToken();
    if (token) headers.Authorization = `Bearer ${token}`;

    const response = await fetch(`${API_BASE_URL}${endpoint}`, { headers });
    if (!response.ok) {
      throw new Error(`HTTP error! status: ${response.status}`);
    }
    return response.json();
  },
  async post(endpoint: string, data: unknown) {
    const headers: HeadersInit = { 'Content-Type': 'application/json' };
    const token = getToken();
    if (token) headers.Authorization = `Bearer ${token}`;

    const response = await fetch(`${API_BASE_URL}${endpoint}`, {
      method: 'POST',
      headers,
      body: JSON.stringify(data),
    });
    if (!response.ok) {
      throw new Error(`HTTP error! status: ${response.status}`);
    }
    return response.json();
  },
};