namespace Common;

public class PostgresOptions
{
    public const string Key = "Postgres";

    public string Host { get; set; } = string.Empty;
    public string? ReadHost { get; set; }
    public int Port { get; set; } = 5432;
    public int? ReadPort { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string DatabaseName { get; set; } = string.Empty;
}