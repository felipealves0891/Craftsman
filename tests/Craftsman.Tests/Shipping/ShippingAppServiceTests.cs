using Craftsman.App.Models;
using Craftsman.App.Services;
using Craftsman.Domain.Events;
using Craftsman.Domain.ProductCatalog.Entities;
using Craftsman.Domain.Production.Entities;
using Craftsman.Domain.Repositories;
using Craftsman.Domain.Sales.Entities;
using Craftsman.Domain.Sales.ObjectValues;
using Craftsman.Domain.Shipping.Entities;
using Craftsman.Domain.Shipping.Services;
using Craftsman.Infra.Persistence;
using Craftsman.Infra.Persistence.Entities;
using Craftsman.Infra.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Craftsman.Tests.Shipping;

public sealed class ShippingAppServiceTests
{
    [Fact]
    public async Task Shipment_list_includes_customer_name_for_matching_order_and_null_when_missing()
    {
        await using var dbContext = CreateDbContext();
        var orderRepository = new OrderRepository(dbContext);
        var shipmentRepository = new ShipmentRepository(dbContext);
        var customerRepository = new CustomerRepository(dbContext);
        var customer = new Customer(Guid.NewGuid(), "Ana Maria");
        var orderWithCustomer = new Order(
            Guid.NewGuid(),
            new OrderOrigin("Manual", "PED-CUSTOMER-001"),
            [new OrderItem(Guid.NewGuid(), "ITEM-1", "Bolsa", 1, new Money(30, "BRL"))],
            customer: customer);
        var orderWithoutCustomer = new Order(
            Guid.NewGuid(),
            new OrderOrigin("Manual", "PED-CUSTOMER-002"),
            [new OrderItem(Guid.NewGuid(), "ITEM-2", "Carteira", 1, new Money(20, "BRL"))]);
        var shipmentWithCustomer = new Shipment(Guid.NewGuid(), orderWithCustomer.Id, "TRACK-1");
        var shipmentWithoutCustomer = new Shipment(Guid.NewGuid(), orderWithoutCustomer.Id, "TRACK-2");

        await customerRepository.AddAsync(customer);
        await orderRepository.AddAsync(orderWithCustomer);
        await orderRepository.AddAsync(orderWithoutCustomer);
        await shipmentRepository.AddAsync(shipmentWithCustomer);
        await shipmentRepository.AddAsync(shipmentWithoutCustomer);
        await dbContext.SaveChangesAsync();
        var service = CreateShippingAppService(dbContext);

        var shipments = await service.ListAsync();

        Assert.Equal("Ana Maria", Assert.Single(shipments, shipment => shipment.Id == shipmentWithCustomer.Id).CustomerName);
        Assert.Null(Assert.Single(shipments, shipment => shipment.Id == shipmentWithoutCustomer.Id).CustomerName);
    }

    [Fact]
    public async Task Order_selection_returns_available_orders_with_items()
    {
        await using var dbContext = CreateDbContext();
        var orderRepository = new OrderRepository(dbContext);
        var availableOrder = new Order(
            Guid.NewGuid(),
            new OrderOrigin("Manual", "PED-001"),
            [new OrderItem(Guid.NewGuid(), "ITEM-1", "Bolsa", 2, new Money(25, "BRL"))],
            shippingDate: new DateOnly(2027, 5, 10));
        var deliveredOrder = new Order(
            Guid.NewGuid(),
            new OrderOrigin("Manual", "PED-002"),
            [new OrderItem(Guid.NewGuid(), "ITEM-2", "Carteira", 1, new Money(15, "BRL"))],
            OrderStatus.Delivered);

        await orderRepository.AddAsync(availableOrder);
        await orderRepository.AddAsync(deliveredOrder);
        await dbContext.SaveChangesAsync();
        var service = CreateOrderQueryService(dbContext);

        var orders = await service.ListShipmentOrderSelectionsAsync();

        var order = Assert.Single(orders);
        Assert.Equal(availableOrder.Id, order.Id);
        Assert.Equal("Manual", order.Source);
        Assert.Equal("PED-001", order.ExternalOrderId);
        Assert.Equal(new DateOnly(2027, 5, 10), order.ShippingDate);
        var item = Assert.Single(order.Items);
        Assert.Equal("Bolsa", item.Description);
        Assert.Equal(2, item.Quantity);
    }

    [Fact]
    public async Task Create_shipment_uses_selected_order_id()
    {
        await using var dbContext = CreateDbContext();
        var orderRepository = new OrderRepository(dbContext);
        var shipmentRepository = new ShipmentRepository(dbContext);
        var order = new Order(
            Guid.NewGuid(),
            new OrderOrigin("Manual", "PED-003"),
            [new OrderItem(Guid.NewGuid(), "ITEM-1", "Bolsa", 1, new Money(30, "BRL"))]);
        await orderRepository.AddAsync(order);
        await dbContext.SaveChangesAsync();
        var service = CreateShippingAppService(dbContext);

        await service.CreateAsync(new CreateShipmentInputModel
        {
            OrderId = order.Id,
            TrackingCode = "TRACK-1"
        });

        var shipment = Assert.Single(await shipmentRepository.ListAsync(ShipmentStatus.Created));
        Assert.Equal(order.Id, shipment.OrderId);
        Assert.Equal("TRACK-1", shipment.TrackingCode);
    }

    [Fact]
    public async Task Updating_shipment_to_in_transit_marks_order_as_shipped()
    {
        await using var dbContext = CreateDbContext();
        var orderRepository = new OrderRepository(dbContext);
        var shipmentRepository = new ShipmentRepository(dbContext);
        var order = new Order(
            Guid.NewGuid(),
            new OrderOrigin("Manual", "PED-SHIP-001"),
            [new OrderItem(Guid.NewGuid(), "ITEM-1", "Bolsa", 1, new Money(30, "BRL"))],
            OrderStatus.InProduction);
        var shipment = new Shipment(Guid.NewGuid(), order.Id, "TRACK-1");

        await orderRepository.AddAsync(order);
        await shipmentRepository.AddAsync(shipment);
        await dbContext.SaveChangesAsync();
        var service = CreateShippingAppService(dbContext);

        await service.UpdateStatusAsync(shipment.Id, ShipmentStatus.InTransit);

        var loaded = await orderRepository.GetByIdAsync(order.Id);
        Assert.Equal(OrderStatus.Shipped, loaded?.Status);
    }

    [Fact]
    public async Task Updating_shipment_to_in_transit_rejects_order_outside_production()
    {
        await using var dbContext = CreateDbContext();
        var orderRepository = new OrderRepository(dbContext);
        var shipmentRepository = new ShipmentRepository(dbContext);
        var order = new Order(
            Guid.NewGuid(),
            new OrderOrigin("Manual", "PED-SHIP-BLOCKED"),
            [new OrderItem(Guid.NewGuid(), "ITEM-1", "Bolsa", 1, new Money(30, "BRL"))],
            OrderStatus.ReadyForProduction);
        var shipment = new Shipment(Guid.NewGuid(), order.Id, "TRACK-1");

        await orderRepository.AddAsync(order);
        await shipmentRepository.AddAsync(shipment);
        await dbContext.SaveChangesAsync();
        var service = CreateShippingAppService(dbContext);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.UpdateStatusAsync(shipment.Id, ShipmentStatus.InTransit));

        Assert.Contains("cannot be shipped", exception.Message);
    }

    [Fact]
    public async Task Updating_shipment_to_delivered_marks_order_as_delivered()
    {
        await using var dbContext = CreateDbContext();
        var orderRepository = new OrderRepository(dbContext);
        var shipmentRepository = new ShipmentRepository(dbContext);
        var order = new Order(
            Guid.NewGuid(),
            new OrderOrigin("Manual", "PED-DELIVERED-001"),
            [new OrderItem(Guid.NewGuid(), "ITEM-1", "Bolsa", 1, new Money(30, "BRL"))],
            OrderStatus.Shipped);
        var shipment = new Shipment(Guid.NewGuid(), order.Id, "TRACK-1", ShipmentStatus.InTransit);

        await orderRepository.AddAsync(order);
        await shipmentRepository.AddAsync(shipment);
        await dbContext.SaveChangesAsync();
        var service = CreateShippingAppService(dbContext);

        await service.UpdateStatusAsync(shipment.Id, ShipmentStatus.Delivered);

        var loaded = await orderRepository.GetByIdAsync(order.Id);
        Assert.Equal(OrderStatus.Delivered, loaded?.Status);
    }

    [Fact]
    public async Task Create_shipment_rejects_missing_or_unavailable_order()
    {
        await using var dbContext = CreateDbContext();
        var service = CreateShippingAppService(dbContext);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CreateAsync(new CreateShipmentInputModel { OrderId = Guid.NewGuid() }));

        Assert.Contains("Pedido selecionado", exception.Message);
    }

    [Fact]
    public async Task Order_query_lists_orders_and_returns_detail_or_null()
    {
        await using var dbContext = CreateDbContext();
        var orderRepository = new OrderRepository(dbContext);
        var order = new Order(
            Guid.NewGuid(),
            new OrderOrigin("Manual", "PED-DETAIL-001"),
            [new OrderItem(Guid.NewGuid(), "ITEM-1", "Bolsa", 1, new Money(30, "BRL"))]);
        await orderRepository.AddAsync(order);
        await dbContext.SaveChangesAsync();
        var service = CreateOrderQueryService(dbContext);

        var list = await service.ListAsync();
        var detail = await service.GetDetailAsync(order.Id);

        Assert.Equal(order.Id, Assert.Single(list).Id);
        Assert.Equal(order.Id, detail?.Id);
        Assert.Single(detail!.Items);
        Assert.Null(await service.GetDetailAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task Order_query_detail_includes_production_product_name_and_falls_back_to_product_id()
    {
        await using var dbContext = CreateDbContext();
        var orderRepository = new OrderRepository(dbContext);
        var order = new Order(
            Guid.NewGuid(),
            new OrderOrigin("Manual", "PED-DETAIL-PRODUCTION"),
            [new OrderItem(Guid.NewGuid(), "ITEM-1", "Caneca", 1, new Money(30, "BRL"))]);
        await orderRepository.AddAsync(order);

        var productId = Guid.NewGuid();
        var missingProductId = Guid.NewGuid();
        var emptyNameProductId = Guid.NewGuid();
        await new ProductRepository(dbContext).AddAsync(new Product(productId, "Caneca artesanal"));
        dbContext.Products.Add(new ProductEntity { Id = emptyNameProductId, Name = string.Empty, Status = "Active" });
        var taskRepository = new ProductionTaskRepository(dbContext);
        var namedTask = new ProductionTask(Guid.NewGuid(), order.Id, order.Items.Single().Id, productId, 1);
        var missingProductTask = new ProductionTask(Guid.NewGuid(), order.Id, order.Items.Single().Id, missingProductId, 1);
        var emptyNameTask = new ProductionTask(Guid.NewGuid(), order.Id, order.Items.Single().Id, emptyNameProductId, 1);
        await taskRepository.AddAsync(namedTask);
        await taskRepository.AddAsync(missingProductTask);
        await taskRepository.AddAsync(emptyNameTask);
        await dbContext.SaveChangesAsync();

        var detail = await CreateOrderQueryService(dbContext).GetDetailAsync(order.Id);

        Assert.Equal("Caneca artesanal", Assert.Single(detail!.ProductionTasks, task => task.Id == namedTask.Id).ProductName);
        Assert.Equal(missingProductId.ToString(), Assert.Single(detail.ProductionTasks, task => task.Id == missingProductTask.Id).ProductName);
        Assert.Equal(emptyNameProductId.ToString(), Assert.Single(detail.ProductionTasks, task => task.Id == emptyNameTask.Id).ProductName);
    }

    [Fact]
    public async Task Order_query_list_calculates_net_total_from_items_and_discount()
    {
        await using var dbContext = CreateDbContext();
        var orderRepository = new OrderRepository(dbContext);
        var discountedOrder = new Order(
            Guid.NewGuid(),
            new OrderOrigin("Manual", "PED-NET-TOTAL-001"),
            [
                new OrderItem(Guid.NewGuid(), "ITEM-1", "Bolsa", 2, new Money(30, "BRL")),
                new OrderItem(Guid.NewGuid(), "ITEM-2", "Caneca", 1, new Money(20, "BRL"))
            ],
            discount: new OrderDiscount("Desconto de teste", new Money(15, "BRL")));
        var orderWithoutDiscount = new Order(
            Guid.NewGuid(),
            new OrderOrigin("Manual", "PED-NET-TOTAL-002"),
            [new OrderItem(Guid.NewGuid(), "ITEM-3", "Camiseta", 3, new Money(12, "BRL"))]);
        await orderRepository.AddAsync(discountedOrder);
        await orderRepository.AddAsync(orderWithoutDiscount);
        await dbContext.SaveChangesAsync();

        var listedOrders = await CreateOrderQueryService(dbContext).ListAsync();

        Assert.Equal(65m, Assert.Single(listedOrders, order => order.Id == discountedOrder.Id).NetTotalAmount);
        Assert.Equal(36m, Assert.Single(listedOrders, order => order.Id == orderWithoutDiscount.Id).NetTotalAmount);
    }

    [Fact]
    public async Task Shipping_model_preserves_input_and_rejects_unavailable_order()
    {
        await using var dbContext = CreateDbContext();
        var orderRepository = new OrderRepository(dbContext);
        var deliveredOrder = new Order(
            Guid.NewGuid(),
            new OrderOrigin("Manual", "PED-UNAVAILABLE-001"),
            [new OrderItem(Guid.NewGuid(), "ITEM-1", "Bolsa", 1, new Money(30, "BRL"))],
            OrderStatus.Delivered);
        await orderRepository.AddAsync(deliveredOrder);
        await dbContext.SaveChangesAsync();
        var service = CreateShippingAppService(dbContext);
        var input = new CreateShipmentInputModel { TrackingCode = "TRACK-INPUT" };

        var model = await service.BuildCreateModelAsync(deliveredOrder.Id, input);

        Assert.Same(input, model);
        Assert.Equal(deliveredOrder.Id, model.OrderId);
        Assert.Empty(model.AvailableOrders);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CreateAsync(new CreateShipmentInputModel { OrderId = deliveredOrder.Id }));

        Assert.Contains("nao foi encontrado", exception.Message);
    }

    private static ShippingAppService CreateShippingAppService(AppDbContext dbContext)
    {
        var shipmentRepository = new ShipmentRepository(dbContext);
        return new ShippingAppService(
            shipmentRepository,
            CreateOrderQueryService(dbContext),
            new ShippingService(
                shipmentRepository,
                new OrderRepository(dbContext),
                new UnitOfWork(dbContext),
                new NoOpDomainEventPublisher()));
    }

    private static OrderQueryService CreateOrderQueryService(AppDbContext dbContext)
    {
        return new OrderQueryService(
            new OrderRepository(dbContext),
            new ProductRepository(dbContext),
            new ProductionTaskRepository(dbContext),
            new ShipmentRepository(dbContext));
    }

    private static AppDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    private sealed class NoOpDomainEventPublisher : IDomainEventPublisher
    {
        public Task PublishAsync<TEvent>(TEvent domainEvent, CancellationToken cancellationToken = default)
            where TEvent : IDomainEvent
        {
            return Task.CompletedTask;
        }
    }
}
