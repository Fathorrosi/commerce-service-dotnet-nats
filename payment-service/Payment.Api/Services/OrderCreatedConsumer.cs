using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using NATS.Client;
using Payment.Api.DbContexts;
using Payment.Api.Entities;

namespace Payment.Api.Services;

public class OrderCreatedConsumer : BackgroundService
{
    private IConnection? _connection;
    private readonly IConfiguration _config;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<OrderCreatedConsumer> _logger;

    public OrderCreatedConsumer(IConfiguration config, IServiceProvider serviceProvider, ILogger<OrderCreatedConsumer> logger)
    {
        _config = config;
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var cf = new ConnectionFactory();
        var url = _config["NATS:URL"];
        _connection = cf.CreateConnection(url);
        
        _logger.LogInformation("NATS Consumer connected to {Url}", url);

        _connection.SubscribeAsync("order.created", (sender, args) =>
        {
            try
            {
                var json = System.Text.Encoding.UTF8.GetString(args.Message.Data);
                _logger.LogInformation("Received NATS message on subject 'order.created'");
                _logger.LogDebug("NATS message data: {Data}", json);
                
                var orderEvent = JsonSerializer.Deserialize<OrderCreatedEvent>(json);

                if (orderEvent != null && orderEvent.Status == "pending")
                {
                    _logger.LogInformation("Processing order created event - OrderId: {OrderId}, CustomerId: {CustomerId}, TotalAmount: {TotalAmount}", 
                        orderEvent.OrderId, orderEvent.CustomerId, orderEvent.TotalAmount);

                    using var scope = _serviceProvider.CreateScope();
                    var dbContext = scope.ServiceProvider.GetRequiredService<PaymentDbContext>();

                    // Create payment
                    var payment = new Entities.Payment
                    {
                        Id = Guid.NewGuid(),
                        OrderId = orderEvent.OrderId,
                        CustomerId = orderEvent.CustomerId,
                        Amount = orderEvent.TotalAmount,
                        Method = "pending", // Will be updated by customer
                        Status = "pending",
                        CreatedAt = DateTime.UtcNow
                    };

                    dbContext.Payments.Add(payment);
                    dbContext.SaveChanges();

                    _logger.LogInformation("💳 Payment created: Order {OrderId}, amount ${Amount}, status {Status}", 
                        orderEvent.OrderId, orderEvent.TotalAmount, "pending");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing order.created event");
            }
        });

        return Task.CompletedTask;
    }
}

public class OrderCreatedEvent
{
    public Guid OrderId { get; set; }
    public Guid CustomerId { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public List<OrderItemEvent> Items { get; set; } = new();
}

public class OrderItemEvent
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Subtotal { get; set; }
}
