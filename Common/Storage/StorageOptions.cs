namespace Common.Storage;

public class StorageOptions
{
    public const string Key = "Storage";

    public string Endpoint { get; set; } = string.Empty;
    public int Port { get; set; } = 9000;
    public string AccessKey { get; set; } = string.Empty;
    public string SecretKey { get; set; } = string.Empty;
    public string BucketPrefix { get; set; } = string.Empty;
}