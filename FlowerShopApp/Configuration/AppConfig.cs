using System;
using System.IO;
using System.Text.Json;

namespace FlowerShopApp.Configuration;

/// <summary>
/// Читает строку подключения из appsettings.json.
/// Переменная окружения FLOWERSHOP_CONNECTION_STRING имеет приоритет.
/// </summary>
public static class AppConfig
{
    private const string FallbackConnectionString =
        @"Server=.\SQLEXPRESS;Database=online_flower_store;Trusted_Connection=True;TrustServerCertificate=True;";

    private static readonly Lazy<string> ConnectionStringLazy = new(LoadConnectionString);

    public static string ConnectionString => ConnectionStringLazy.Value;

    private static string LoadConnectionString()
    {
        string? environmentValue = Environment.GetEnvironmentVariable("FLOWERSHOP_CONNECTION_STRING");
        if (!string.IsNullOrWhiteSpace(environmentValue))
            return environmentValue.Trim();

        string path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (!File.Exists(path))
            return FallbackConnectionString;

        using FileStream stream = File.OpenRead(path);
        using JsonDocument document = JsonDocument.Parse(stream, new JsonDocumentOptions
        {
            AllowTrailingCommas = true,
            CommentHandling = JsonCommentHandling.Skip
        });

        if (document.RootElement.TryGetProperty("ConnectionStrings", out JsonElement connectionStrings) &&
            connectionStrings.TryGetProperty("DefaultConnection", out JsonElement connectionString) &&
            connectionString.GetString() is { Length: > 0 } value)
        {
            return value;
        }

        throw new InvalidOperationException(
            "В appsettings.json не найдена строка подключения ConnectionStrings:DefaultConnection.");
    }
}
