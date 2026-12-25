namespace Api.Extensions;

public static class HttpRequestExtensions
{
    // Expected Accept-Language formats: "ar", "ar-EG", "en", "en-US", "ar-EG,ar;q=0.9,en;q=0.8",
    // or empty/missing (falls back to "en"; any non-"ar" primary tag also defaults to "en").
    public static string GetLanguage(this HttpRequest request)
    {
        var header = request.Headers.AcceptLanguage.ToString();
        if (string.IsNullOrWhiteSpace(header))
            return "en";

        var first = header.Split(',')[0].Split(';')[0].Trim();
        var primary = first.Split('-')[0];

        return primary.Equals("ar", StringComparison.OrdinalIgnoreCase) ? "ar" : "en";
    }
}