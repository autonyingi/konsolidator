export const getApiBaseUrl = () => {
  if (typeof window !== 'undefined') {
    // In development, Next.js might run on 3000 while API runs on 5xxx
    // In production (SSG), they are served from the same origin
    if (window.location.port === '3000') {
      return 'http://localhost:5000/api'; // Adjust to your actual local API port if different
    }
    return `${window.location.origin}/api`;
  }
  return '/api';
};
