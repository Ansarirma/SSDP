namespace SSDP.Common.Helpers;

public static class CommonUtils
{
    public static string FormatDate(DateTime date)
    {
        return date.ToString("yyyy-MM-dd HH:mm:ss");
    }

    public static string GetSafeString(string? input)
    {
        return input ?? string.Empty;
    }
}
