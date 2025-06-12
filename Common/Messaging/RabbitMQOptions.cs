namespace Common.Messaging;

public class RabbitMQOptions
{
    public const string Key = "RabbitMQ";

    public string Host { get; set; } = string.Empty;
    public string? ReadHost { get; set; }
    public ushort Port { get; set; } = 5672;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}