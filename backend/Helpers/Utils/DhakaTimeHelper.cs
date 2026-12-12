using System;
using System.Collections.Generic;
using System.Globalization;
using backend.Helpers.Exceptions;
using TimeZoneConverter;

namespace backend.Helpers.Utils
{
    public static class DhakaTimeHelper
    {
        public static readonly TimeZoneInfo DhakaTimeZone = TZConvert.GetTimeZoneInfo("Asia/Dhaka");

        public static string GetDhakaTodayDateString(DateTime? utcNow = null)
        {
            var utc = utcNow ?? DateTime.UtcNow;
            var dhakaTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), DhakaTimeZone);
            return dhakaTime.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        public static (DateTime StartUtc, DateTime EndUtc) GetUtcDayBoundsForDhakaDate(string dateStr)
        {
            if (string.IsNullOrWhiteSpace(dateStr) ||
                !DateOnly.TryParseExact(dateStr.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            {
                throw new BadRequestException("Date must be in YYYY-MM-DD format.", new Dictionary<string, string[]>
                {
                    ["date"] = new[] { "Date must be a valid date in YYYY-MM-DD format." }
                });
            }

            var startDhaka = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);
            var endDhaka = date.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);

            var startUtc = TimeZoneInfo.ConvertTimeToUtc(startDhaka, DhakaTimeZone);
            var endUtc = TimeZoneInfo.ConvertTimeToUtc(endDhaka, DhakaTimeZone);

            return (startUtc, endUtc);
        }

        public static DateTime NormalizeAndValidateReceivedAt(DateTimeOffset? receivedAt, DateTime? utcNow = null)
        {
            var now = utcNow ?? DateTime.UtcNow;
            if (!receivedAt.HasValue)
            {
                return now;
            }

            var receivedUtc = receivedAt.Value.UtcDateTime;
            if (receivedUtc > now)
            {
                throw new BadRequestException("receivedAt cannot be in the future.", new Dictionary<string, string[]>
                {
                    ["receivedAt"] = new[] { "Payment timestamp cannot be in the future." }
                });
            }

            return receivedUtc;
        }
    }
}
