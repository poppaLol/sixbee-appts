using SixBee.Appointments.Utils;
using Xunit;

namespace SixBee.Appointments.Tests;

public class DateTimeHelperTests
{
    [Fact]
    public void UkLocalToUtc_Converts_Gmt_Winter_Correctly()
    {
        var ukLocal = new DateTime(2026, 1, 15, 10, 30, 0);

        var utc = DateTimeHelper.UkLocalToUtc(ukLocal);

        Assert.Equal(DateTimeKind.Utc, utc.Kind);
        Assert.Equal(new DateTime(2026, 1, 15, 10, 30, 0, DateTimeKind.Utc), utc);
    }

    [Fact]
    public void UkLocalToUtc_Converts_Bst_Summer_Correctly()
    {
        var ukLocal = new DateTime(2026, 7, 15, 10, 30, 0);

        var utc = DateTimeHelper.UkLocalToUtc(ukLocal);

        Assert.Equal(DateTimeKind.Utc, utc.Kind);
        Assert.Equal(new DateTime(2026, 7, 15, 9, 30, 0, DateTimeKind.Utc), utc);
    }

    [Fact]
    public void UtcToUkLocal_Converts_Back_To_Uk_Time()
    {
        var utc = new DateTime(2026, 7, 15, 9, 30, 0, DateTimeKind.Utc);

        var ukLocal = DateTimeHelper.UtcToUkLocal(utc);

        Assert.Equal(new DateTime(2026, 7, 15, 10, 30, 0), ukLocal);
    }
}