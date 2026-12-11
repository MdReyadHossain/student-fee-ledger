/// <reference types="vite/client" />

interface ImportMetaEnv {
    readonly VITE_API_BASE_URL?: string;
    readonly VITE_BACKEND_API_URL?: string;
    readonly VITE_PRODUCTION_MODE: string;
    readonly VITE_USER_ACCESS_TOKEN: string;
    readonly VITE_ACCESS_TOKEN_VALIDITY: string;
}

interface ImportMeta {
    readonly env: ImportMetaEnv;
}
