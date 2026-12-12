import { describe, expect, it } from 'vitest';
import {
    dhakaLocalInputToIsoWithOffset,
    formatDhakaDateTime,
    getTodayDhakaDateInput,
} from '../helpers/utils/dhakaTime';

describe('dhakaTime', () => {
    it('formats UTC timestamp in Asia/Dhaka (UTC+6)', () => {
        // 2026-12-11T19:00:00Z == 2026-12-12 01:00:00 am in Dhaka
        const formatted = formatDhakaDateTime('2026-12-11T19:00:00Z');
        expect(formatted).toContain('12 Dec 2026');
    });

    it('computes YYYY-MM-DD in Asia/Dhaka across UTC midnight boundary', () => {
        expect(getTodayDhakaDateInput(new Date('2026-12-11T18:30:00Z'))).toBe('2026-12-12');
        expect(getTodayDhakaDateInput(new Date('2026-12-11T17:30:00Z'))).toBe('2026-12-11');
    });

    it('attaches +06:00 offset to datetime-local input values', () => {
        expect(dhakaLocalInputToIsoWithOffset('2026-12-12T10:30')).toBe('2026-12-12T10:30:00+06:00');
        expect(dhakaLocalInputToIsoWithOffset('')).toBeUndefined();
    });
});
