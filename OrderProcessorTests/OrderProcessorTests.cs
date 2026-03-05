using System;
using Moq;
using OrderProcessorApp;
using Xunit;

namespace OrderProcessorTests;

public class OrderProcessorTests
{
    [Fact]
    public void Positive_ProcessOrder_ReturnsTrue_WhenAmountIsValid()
    {
        var dbMock = new Mock<IDatabase>();
        dbMock.Setup(d => d.IsConnected).Returns(true);

        var emailMock = new Mock<IEmailService>();

        var processor = new OrderProcessor(dbMock.Object, emailMock.Object);

        var order = new Order
        {
            Id = 1,
            TotalAmount = 50,
            CustomerEmail = "test@mail.com"
        };

        var result = processor.ProcessOrder(order);

        Assert.True(result);
    }

    [Fact]
    public void Positive_ProcessOrder_SetsIsProcessedTrue()
    {
        var dbMock = new Mock<IDatabase>();
        dbMock.Setup(d => d.IsConnected).Returns(true);

        var emailMock = new Mock<IEmailService>();

        var processor = new OrderProcessor(dbMock.Object, emailMock.Object);

        var order = new Order
        {
            Id = 2,
            TotalAmount = 50,
            CustomerEmail = "test@mail.com"
        };

        processor.ProcessOrder(order);

        Assert.True(order.IsProcessed);
    }

    [Fact]
    public void Positive_ProcessOrder_CallsDatabaseSave()
    {
        var dbMock = new Mock<IDatabase>();
        dbMock.Setup(d => d.IsConnected).Returns(true);

        var emailMock = new Mock<IEmailService>();

        var processor = new OrderProcessor(dbMock.Object, emailMock.Object);

        var order = new Order
        {
            Id = 3,
            TotalAmount = 50,
            CustomerEmail = "test@mail.com"
        };

        processor.ProcessOrder(order);

        dbMock.Verify(d => d.Save(order), Times.Once);
    }

    [Fact]
    public void Positive_ProcessOrder_SendsEmail_WhenAmountGreaterThan100()
    {
        var dbMock = new Mock<IDatabase>();
        dbMock.Setup(d => d.IsConnected).Returns(true);

        var emailMock = new Mock<IEmailService>();

        var processor = new OrderProcessor(dbMock.Object, emailMock.Object);

        var order = new Order
        {
            Id = 4,
            TotalAmount = 150,
            CustomerEmail = "test@mail.com"
        };

        processor.ProcessOrder(order);

        emailMock.Verify(
            e => e.SendOrderConfirmation(order.CustomerEmail, order.Id),
            Times.Once);
    }

    [Fact]
    public void Positive_ProcessOrder_ConnectsDatabase_WhenNotConnected()
    {
        var dbMock = new Mock<IDatabase>();
        dbMock.Setup(d => d.IsConnected).Returns(false);

        var emailMock = new Mock<IEmailService>();

        var processor = new OrderProcessor(dbMock.Object, emailMock.Object);

        var order = new Order
        {
            Id = 5,
            TotalAmount = 50,
            CustomerEmail = "test@mail.com"
        };

        processor.ProcessOrder(order);

        dbMock.Verify(d => d.Connect(), Times.Once);
    }

    [Fact]
    public void Negative_ProcessOrder_ThrowsException_WhenOrderIsNull()
    {
        var dbMock = new Mock<IDatabase>();
        var emailMock = new Mock<IEmailService>();

        var processor = new OrderProcessor(dbMock.Object, emailMock.Object);

        Assert.Throws<ArgumentNullException>(() => processor.ProcessOrder(null!));
    }

    [Fact]
    public void Negative_ProcessOrder_ReturnsFalse_WhenAmountIsZero()
    {
        var dbMock = new Mock<IDatabase>();
        var emailMock = new Mock<IEmailService>();

        var processor = new OrderProcessor(dbMock.Object, emailMock.Object);

        var order = new Order
        {
            Id = 6,
            TotalAmount = 0,
            CustomerEmail = "test@mail.com"
        };

        var result = processor.ProcessOrder(order);

        Assert.False(result);
    }

    [Fact]
    public void Negative_ProcessOrder_ReturnsFalse_WhenAmountIsNegative()
    {
        var dbMock = new Mock<IDatabase>();
        var emailMock = new Mock<IEmailService>();

        var processor = new OrderProcessor(dbMock.Object, emailMock.Object);

        var order = new Order
        {
            Id = 7,
            TotalAmount = -10,
            CustomerEmail = "test@mail.com"
        };

        var result = processor.ProcessOrder(order);

        Assert.False(result);
    }

    [Fact]
    public void Negative_ProcessOrder_DoesNotSendEmail_WhenAmountIs100()
    {
        var dbMock = new Mock<IDatabase>();
        dbMock.Setup(d => d.IsConnected).Returns(true);

        var emailMock = new Mock<IEmailService>();

        var processor = new OrderProcessor(dbMock.Object, emailMock.Object);

        var order = new Order
        {
            Id = 8,
            TotalAmount = 100,
            CustomerEmail = "test@mail.com"
        };

        processor.ProcessOrder(order);

        emailMock.Verify(
            e => e.SendOrderConfirmation(It.IsAny<string>(), It.IsAny<int>()),
            Times.Never);
    }

    [Fact]
    public void Negative_ProcessOrder_ReturnsFalse_WhenDatabaseThrowsException()
    {
        var dbMock = new Mock<IDatabase>();
        dbMock.Setup(d => d.IsConnected).Returns(true);
        dbMock.Setup(d => d.Save(It.IsAny<Order>()))
              .Throws(new Exception());

        var emailMock = new Mock<IEmailService>();

        var processor = new OrderProcessor(dbMock.Object, emailMock.Object);

        var order = new Order
        {
            Id = 9,
            TotalAmount = 200,
            CustomerEmail = "test@mail.com"
        };

        var result = processor.ProcessOrder(order);

        Assert.False(result);
    }
}