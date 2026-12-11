import { describe, expect, it } from 'vitest';
import { render, screen } from '@testing-library/react';
import { DEFAULT_API_BASE_URL, getApiBaseUrl } from '../helpers/config/apiConfig';
import PageTitle from '../components/common/PageTitle';

describe('apiConfig', () => {
    it('prefers VITE_API_BASE_URL and strips trailing slashes', () => {
        expect(
            getApiBaseUrl({
                VITE_API_BASE_URL: 'http://localhost:8080/',
                VITE_BACKEND_API_URL: 'http://127.0.0.1:7000/v1/',
            })
        ).toBe('http://localhost:8080');
    });

    it('falls back to VITE_BACKEND_API_URL if VITE_API_BASE_URL is unset', () => {
        expect(
            getApiBaseUrl({
                VITE_BACKEND_API_URL: 'http://127.0.0.1:7000/v1/',
            })
        ).toBe('http://127.0.0.1:7000/v1');
    });

    it('defaults to http://localhost:8080 when no env var is set', () => {
        expect(getApiBaseUrl({})).toBe(DEFAULT_API_BASE_URL);
    });
});

describe('PageTitle component', () => {
    it('renders title and subtitle', () => {
        render(<PageTitle title="Student Fee & Due Ledger" subTitle="Branch Counter" />);
        expect(screen.getByText('Student Fee & Due Ledger')).toBeInTheDocument();
        expect(screen.getByText('Branch Counter')).toBeInTheDocument();
    });
});
