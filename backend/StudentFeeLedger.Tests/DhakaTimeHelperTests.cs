using backend.Helpers.Exceptions;
using backend.Helpers.Utils;

namespace StudentFeeLedger.Tests;

public class DhakaTimeHelperTests
{
    [Fact]
    public void GetUtcDayBoundsForDhakaDate_ConvertsDhakaMidnightToUtcMinus6Hours()
    {
        var (startUtc, endUtc) = DhakaTimeHelper.GetUtcDayBoundsForDhakaDate("2026-12-12");

        Assert.Equal(new DateTime(2026, 12, 11, 18, 0, 0, DateTimeKind.Utc), startUtc);
        Assert.Equal(new DateTime(2026, 12, 12, 18, 0, 0, DateTimeKind.Utc), endUtc);
    }

    [Fact]
    public void GetDhakaTodayDateString_CrossesMidnightAt1800Utc()
    {
        // 2026-12-11 19:00 UTC == 2026-12-12 01:00 Asia/Dhaka
        var utc = new DateTime(2026, 12, 11, 19, 0, 0, DateTimeKind.Utc);
        Assert.Equal("2026-12-12", DhakaTimeHelper.GetDhakaTodayDateString(utc));

        // 2026-12-11 17:59 UTC == 2026-12-11 23:59 Asia/Dhaka
        var utcBefore = new DateTime(2026, 12, 11, 17, 59, 0, DateTimeKind.Utc);
        Assert.Equal("2026-12-11", DhakaTimeHelper.GetDhakaTodayDateString(utcBefore));
    }

    [Fact]
    public void NormalizeAndValidateReceivedAt_RejectsFutureTimestamp()
    {
        var nowUtc = new DateTime(2026, 12, 12, 6, 0, 0, DateTimeKind.Utc);
        var future = new DateTimeOffset(nowUtc.AddMinutes(1), TimeSpan.Zero);

        Assert.Throws<BadRequestException>(() =>
            DhakaTimeHelper.NormalizeAndValidateReceivedAt(future, nowUtc));
    }

    [Theory]
    [InlineData("")]
    [InlineData("2026/12/12")]
    [InlineData("12-12-2026")]
    public void GetUtcDayBoundsForDhakaDate_RejectsInvalidDateFormat(string badDate)
    {
        Assert.Throws<BadRequestException>(() =>
            DhakaTimeHelper.GetUtcDayBoundsForDhakaDate(badDate));
    }
}
