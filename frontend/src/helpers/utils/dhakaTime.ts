const DHAKA_TIMEZONE = 'Asia/Dhaka';

export function formatDhakaDateTime(value: string | Date | null | undefined): string {
    if (!value) return '—';
    const date = typeof value === 'string' ? new Date(value) : value;
    if (Number.isNaN(date.getTime())) return '—';

    return new Intl.DateTimeFormat('en-GB', {
        timeZone: DHAKA_TIMEZONE,
        year: 'numeric',
        month: 'short',
        day: '2-digit',
        hour: '2-digit',
        minute: '2-digit',
        second: '2-digit',
        hour12: true,
    }).format(date);
}

export function formatDhakaDate(value: string | Date | null | undefined): string {
    if (!value) return '—';
    const date = typeof value === 'string' ? new Date(value) : value;
    if (Number.isNaN(date.getTime())) return '—';

    return new Intl.DateTimeFormat('en-GB', {
        timeZone: DHAKA_TIMEZONE,
        year: 'numeric',
        month: 'short',
        day: '2-digit',
    }).format(date);
}

export function getTodayDhakaDateInput(now: Date = new Date()): string {
    const parts = new Intl.DateTimeFormat('en-CA', {
        timeZone: DHAKA_TIMEZONE,
        year: 'numeric',
        month: '2-digit',
        day: '2-digit',
    }).formatToParts(now);

    const year = parts.find((p) => p.type === 'year')?.value ?? '1970';
    const month = parts.find((p) => p.type === 'month')?.value ?? '01';
    const day = parts.find((p) => p.type === 'day')?.value ?? '01';

    return `${year}-${month}-${day}`;
}

export function dhakaLocalInputToIsoWithOffset(localDateTimeValue: string): string | undefined {
    const trimmed = localDateTimeValue?.trim();
    if (!trimmed) return undefined;

    // datetime-local gives YYYY-MM-DDTHH:mm (or with seconds)
    if (trimmed.length === 16) {
        return `${trimmed}:00+06:00`;
    }
    if (trimmed.length === 19) {
        return `${trimmed}+06:00`;
    }
    return trimmed;
}

export function formatBdt(amount: number | null | undefined): string {
    const val = Number.isFinite(amount) ? Number(amount) : 0;
    return `${val.toLocaleString('en-US')} BDT`;
}
