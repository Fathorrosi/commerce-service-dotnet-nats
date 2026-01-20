using System.Text.Json;
using NATS.Client;

public class NatsPublisher
{
    private readonly IConnection _connection;
    private readonly ILogger<NatsPublisher> _logger;

    public NatsPublisher(IConfiguration config, ILogger<NatsPublisher> logger)
    {
        _logger = logger;
        var url = config["NATS:URL"];
        _connection = new ConnectionFactory().CreateConnection(url);
        _logger.LogInformation("NATS Publisher connected to {Url}", url);
    }

    public void Publish<T>(string subject, T data)
    {
        var json = JsonSerializer.Serialize(data);
        var bytes = System.Text.Encoding.UTF8.GetBytes(json);
        _connection.Publish(subject, bytes);
        
        _logger.LogInformation("Published to NATS subject: {Subject}", subject);
        _logger.LogDebug("NATS message data: {Data}", json);
    }
}
