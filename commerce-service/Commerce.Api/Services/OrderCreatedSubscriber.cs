using System.Text.Json;
using NATS.Client;

public class OrderCreatedSubscriber : BackgroundService
{
    private IConnection _connection;
    private readonly IConfiguration _config;

    public OrderCreatedSubscriber(IConfiguration config)
    {
        _config = config;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var cf = new ConnectionFactory();
        var url = _config["NATS:URL"];
        _connection = cf.CreateConnection(url);

        _connection.SubscribeAsync("order.created", (sender, args) =>
        {
            var json = System.Text.Encoding.UTF8.GetString(args.Message.Data);
            var evt = JsonSerializer.Deserialize<OrderCreatedEvent>(json);

            Console.WriteLine($"📩 Notification: Order {evt!.OrderId} created, status {evt.Status}");
        });

        return Task.CompletedTask;
    }
}

public record OrderCreatedEvent(
    Guid OrderId,
    Guid UserId,
    decimal Amount,
    string Status,
    DateTime CreatedAt
);
