using SixBee.Appointments.Utils;

namespace SixBee.Appointments.Tests;

public class AppointmentReferenceGeneratorTests
{
    [Fact]
    public void Generate_Returns_Correct_Format()
    {
        var createdAt = new DateTime(2026, 4, 10, 12, 0, 0, DateTimeKind.Utc);
        var id = 123;

        var result = AppointmentReferenceGenerator.Generate(createdAt, id);

        Assert.Equal("APT-0410-0123", result);
    }

    [Fact]
    public void Generate_ZeroPads_Id_To_Four_Digits()
    {
        var createdAt = new DateTime(2026, 4, 10, 12, 0, 0, DateTimeKind.Utc);
        var id = 1;

        var result = AppointmentReferenceGenerator.Generate(createdAt, id);

        Assert.Equal("APT-0410-0001", result);
    }

    [Fact]
    public void Generate_Does_Not_Truncate_Larger_Id()
    {
        var createdAt = new DateTime(2026, 4, 10, 12, 0, 0, DateTimeKind.Utc);
        var id = 12345;

        var result = AppointmentReferenceGenerator.Generate(createdAt, id);

        Assert.Equal("APT-0410-12345", result);
    }

    [Fact]
    public void Generate_Uses_Month_And_Day_From_Date()
    {
        var createdAt = new DateTime(2025, 12, 25, 0, 0, 0, DateTimeKind.Utc);
        var id = 42;

        var result = AppointmentReferenceGenerator.Generate(createdAt, id);

        Assert.Equal("APT-1225-0042", result);
    }

    [Theory]
    [InlineData(0, "APT-0410-0000")]
    [InlineData(9, "APT-0410-0009")]
    [InlineData(99, "APT-0410-0099")]
    public void Generate_Pads_Small_Ids_Correctly(long id, string expected)
    {
        var createdAt = new DateTime(2026, 4, 10, 0, 0, 0, DateTimeKind.Utc);

        var result = AppointmentReferenceGenerator.Generate(createdAt, id);

        Assert.Equal(expected, result);
    }
}