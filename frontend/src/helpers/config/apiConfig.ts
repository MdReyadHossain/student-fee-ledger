export const DEFAULT_API_BASE_URL = 'http://localhost:8080';

export function getApiBaseUrl(
    env: { VITE_API_BASE_URL?: string; VITE_BACKEND_API_URL?: string } = import.meta.env
): string {
    const baseUrl = env.VITE_API_BASE_URL || env.VITE_BACKEND_API_URL || DEFAULT_API_BASE_URL;
    return baseUrl.replace(/\/+$/, '');
}
