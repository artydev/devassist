namespace DevAssist.Config;

public class AlbertOptions
{
    public const string Section = "Albert";

    // The base URL for the API (e.g., https://api.albert.france.fr)
    public string UrlBase { get; set; } = string.Empty;

    // Your Bearer Token / API Key
    public string ApiKey { get; set; } = string.Empty;
}