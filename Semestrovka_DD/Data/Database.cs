using System.Text.Json;
using Npgsql;

namespace SemestrovkaDD.Data;

public sealed class Database
{
    private readonly string _connectionString;
    public Database(string connectionString) => _connectionString = connectionString;
    public NpgsqlConnection OpenConnection()
    {
        var connection = new NpgsqlConnection(_connectionString);
        connection.Open();
        return connection;
    }
    public async Task<NpgsqlConnection> OpenConnectionAsync()
    {
        var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync();
        return connection;
    }
}

public static class DatabaseSettings
{
    public static string ReadConnectionString()
    {
        var environmentValue = Environment.GetEnvironmentVariable("DUNGEONS_DB");
        if (!string.IsNullOrWhiteSpace(environmentValue)) return environmentValue;
        var candidates = new[] { Path.Combine(Directory.GetCurrentDirectory(), "settings.json"), Path.Combine(Directory.GetCurrentDirectory(), "..", "settings.json") };
        var path = candidates.FirstOrDefault(File.Exists) ?? throw new FileNotFoundException("Не найден settings.json. Запустите приложение из папки проекта.");
        using var doc = JsonDocument.Parse(File.ReadAllText(path));
        var value = doc.RootElement.GetProperty("ConnectionString").GetString();
        if (string.IsNullOrWhiteSpace(value)) throw new InvalidOperationException("В settings.json не задан ConnectionString.");
        return value;
    }
}
