namespace OfflineDemo;

public class ApiRoutes(IConfiguration config)
{
    public string Upload { get; private set; } = $"{config["ApiUrl"]}/upload";
    public string Shorts { get; private set; } = $"{config["ApiUrl"]}/shorts";
}
