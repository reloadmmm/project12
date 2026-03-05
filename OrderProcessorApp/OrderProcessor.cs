using System;

namespace OrderProcessorApp;

public interface IDatabase
{
    bool IsConnected { get; }
    void Connect();
    void Save(Order order);
    Order GetOrder(int id);
}

public interface IEmailService
{
    void SendOrderConfirmation(string customerEmail, int orderId);
}

public class Order
{
    public int Id { get; set; }
    public string CustomerEmail { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public bool IsProcessed { get; set; }
}

public class OrderProcessor
{
    private readonly IDatabase _database;
    private readonly IEmailService _emailService;

    public OrderProcessor(IDatabase database, IEmailService emailService)
    {
        _database = database;
        _emailService = emailService;
    }

    public bool ProcessOrder(Order order)
    {
        ValidateOrder(order);

        if (!IsAmountValid(order))
            return false;

        EnsureDatabaseConnection();

        return TryProcessOrder(order);
    }

    private void ValidateOrder(Order order)
    {
        if (order == null)
            throw new ArgumentNullException(nameof(order));
    }

    private bool IsAmountValid(Order order)
    {
        return order.TotalAmount > 0;
    }

    private void EnsureDatabaseConnection()
    {
        if (!_database.IsConnected)
            _database.Connect();
    }

    private bool TryProcessOrder(Order order)
    {
        try
        {
            _database.Save(order);

            SendEmailIfNeeded(order);

            order.IsProcessed = true;
            return true;
        }
        catch
        {
            return false;
        }
    }

    private void SendEmailIfNeeded(Order order)
    {
        if (order.TotalAmount > 100)
        {
            _emailService.SendOrderConfirmation(order.CustomerEmail, order.Id);
        }
    }
}