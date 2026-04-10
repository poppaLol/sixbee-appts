public static class AppointmentReferenceGenerator
{
    public static string Generate(DateTime createdAtUtc, long id)
    {
        return $"APT-{createdAtUtc:MMdd}-{id:D4}";
    }
}