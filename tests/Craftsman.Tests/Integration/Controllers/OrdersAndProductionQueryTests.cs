using System.Net;
using System.Net.Http.Headers;
using Craftsman.Domain.Production.Entities;
using Craftsman.Domain.Sales.Entities;
using Craftsman.Infra.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Craftsman.Tests.Integration.Controllers;

public sealed class OrdersAndProductionQueryTests
{
    [Theory]
    [InlineData(false, null)]
    [InlineData(true, null)]
    [InlineData(true, "Rua <b>Flores</b> & 42")]
    public async Task Order_details_shows_only_the_linked_customer_address_as_text(bool linked, string? address)
    {
        await using var factory = new Integration.Http.TestWebApplicationFactory();
        using var allowed = factory.CreateAuthenticatedClient("Consulta");
        using var denied = factory.CreateAuthenticatedClient("SemPermissao");
        var orderId = Integration.Http.TestDataFixture.OrderId;
        await using (var db = factory.CreateDbContext())
        {
            await Integration.Http.TestDataFixture.SeedOrderAsync(db);
            var customer = new Customer(
                Guid.NewGuid(),
                "Ana Maria",
                phone: address is null ? null : "555-0100",
                address: address ?? (linked ? null : "Rua de outro cliente"));
            await new CustomerRepository(db).AddAsync(customer);
            if (linked)
            {
                var order = await db.Orders.SingleAsync(order => order.Id == orderId);
                order.CustomerId = customer.Id;
                if (address is not null)
                {
                    order.DiscountDescription = "Cupom de teste";
                    order.DiscountAmount = 5m;
                }
            }

            await db.SaveChangesAsync();
        }

        using var response = await allowed.GetAsync($"/Orders/Details/{orderId}");
        using var deniedResponse = await denied.GetAsync($"/Orders/Details/{orderId}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedResponse.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        var customerBlock = html[html.IndexOf("<span>Cliente</span>", StringComparison.Ordinal)..];
        customerBlock = customerBlock[..customerBlock.IndexOf("</div>", StringComparison.Ordinal)];

        if (address is null)
        {
            Assert.DoesNotContain("<small>", customerBlock);
        }
        else
        {
            Assert.Contains("555-0100", customerBlock);
            Assert.Contains($"<small>{WebUtility.HtmlEncode(address)}</small>", customerBlock);
            Assert.Contains("Total estimado", html);
            Assert.Contains("Desconto estimado", html);
            Assert.Contains("Total após o desconto", html);
            Assert.Contains("25,00", html);
            Assert.Contains("5,00", html);
            Assert.Contains("20,00", html);
            Assert.DoesNotContain("Cupom de teste", html);
            Assert.DoesNotContain(address, html);
            Assert.DoesNotContain("Flores", await deniedResponse.Content.ReadAsStringAsync());

            using var listResponse = await allowed.GetAsync("/Orders/Index");
            Assert.Equal(HttpStatusCode.OK, listResponse.StatusCode);
            var listHtml = await listResponse.Content.ReadAsStringAsync();
            Assert.Contains("test-source", listHtml);
            Assert.Contains("Ana Maria", listHtml);
            Assert.DoesNotContain("Flores", listHtml);
        }
    }

    [Fact]
    public async Task Anonymous_read_is_redirected_and_consulta_can_read_orders()
    {
        await using var factory = new Integration.Http.TestWebApplicationFactory();
        using var anonymous = factory.CreateClient(new Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
        using var consulta = factory.CreateAuthenticatedClient("Consulta");
        await using (var db = factory.CreateDbContext())
        {
            await Integration.Http.TestDataFixture.SeedOrderAsync(db);
        }

        using var anonymousResponse = await anonymous.GetAsync("/Orders/Index");
        using var response = await consulta.GetAsync("/Orders/Index");
        var content = await response.Content.ReadAsStringAsync();

        Assert.Contains(anonymousResponse.StatusCode, new[] { HttpStatusCode.Unauthorized, HttpStatusCode.Redirect });
        if (anonymousResponse.StatusCode == HttpStatusCode.Redirect)
        {
            Assert.Equal("/Account/Login", anonymousResponse.Headers.Location?.OriginalString);
        }
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("test-source", content);
    }

    [Fact]
    public async Task Order_details_returns_order_data_and_404_for_unknown_order()
    {
        await using var factory = new Integration.Http.TestWebApplicationFactory();
        using var client = factory.CreateAuthenticatedClient("Consulta");
        await using (var db = factory.CreateDbContext())
        {
            await Integration.Http.TestDataFixture.SeedOrderAsync(db);
        }

        using var response = await client.GetAsync($"/Orders/Details/{Integration.Http.TestDataFixture.OrderId}");
        using var notFound = await client.GetAsync($"/Orders/Details/{Guid.Empty}");
        var content = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("TEST-ORDER-001", content);
        Assert.Contains("Produto de teste", content);
        Assert.Equal(HttpStatusCode.NotFound, notFound.StatusCode);
    }

    [Fact]
    public async Task Order_details_shows_production_preflight_with_available_stock()
    {
        await using var factory = new Integration.Http.TestWebApplicationFactory();
        using var client = factory.CreateAuthenticatedClient("Consulta");
        await using (var db = factory.CreateDbContext())
        {
            await Integration.Http.TestDataFixture.SeedProductionPlanningScenarioAsync(db, stockQuantity: 10m);
        }

        using var response = await client.GetAsync($"/Orders/Details/{Integration.Http.TestDataFixture.OrderId}");
        var content = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("production-preflight-modal", content);
        Assert.Contains("Material de teste", content);
        Assert.Contains("Disponivel", content);
        Assert.Contains("Confirmar envio para producao", content);
    }

    [Fact]
    public async Task Order_details_blocks_production_preflight_when_stock_is_insufficient()
    {
        await using var factory = new Integration.Http.TestWebApplicationFactory();
        using var client = factory.CreateAuthenticatedClient("Consulta");
        await using (var db = factory.CreateDbContext())
        {
            await Integration.Http.TestDataFixture.SeedProductionPlanningScenarioAsync(db, stockQuantity: 3m);
        }

        using var response = await client.GetAsync($"/Orders/Details/{Integration.Http.TestDataFixture.OrderId}");
        var content = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Estoque insuficiente", content);
        Assert.Contains("disabled", content);
    }

    [Fact]
    public async Task Order_details_reports_invalid_product_configuration_in_preflight()
    {
        await using var factory = new Integration.Http.TestWebApplicationFactory();
        using var client = factory.CreateAuthenticatedClient("Consulta");
        await using (var db = factory.CreateDbContext())
        {
            await Integration.Http.TestDataFixture.SeedProductionPlanningScenarioAsync(db, includeBillOfMaterials: false);
        }

        using var response = await client.GetAsync($"/Orders/Details/{Integration.Http.TestDataFixture.OrderId}");
        var content = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("produto sem cadastro ativo ou ficha tecnica valida", content);
        Assert.Contains("disabled", content);
    }

    [Fact]
    public async Task Order_details_reports_missing_product_mapping_in_preflight()
    {
        await using var factory = new Integration.Http.TestWebApplicationFactory();
        using var client = factory.CreateAuthenticatedClient("Consulta");
        await using (var db = factory.CreateDbContext())
        {
            await Integration.Http.TestDataFixture.SeedOrderAsync(db);
            (await db.OrderItems.SingleAsync(item => item.Id == Integration.Http.TestDataFixture.OrderItemId)).ProductId = null;
            await db.SaveChangesAsync();
        }

        using var response = await client.GetAsync($"/Orders/Details/{Integration.Http.TestDataFixture.OrderId}");
        var content = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("item do pedido sem vinculo com produto interno", content);
    }

    [Fact]
    public async Task Order_details_remains_available_for_already_planned_order()
    {
        await using var factory = new Integration.Http.TestWebApplicationFactory();
        using var client = factory.CreateAuthenticatedClient("Consulta");
        await using (var db = factory.CreateDbContext())
        {
            await Integration.Http.TestDataFixture.SeedProductionTaskAsync(db);
        }

        using var response = await client.GetAsync($"/Orders/Details/{Integration.Http.TestDataFixture.OrderId}");
        var content = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Pronto para producao", content);
    }

    [Fact]
    public async Task Production_index_applies_status_and_fixed_date_filters()
    {
        await using var factory = new Integration.Http.TestWebApplicationFactory();
        using var client = factory.CreateAuthenticatedClient("Consulta");
        await using (var db = factory.CreateDbContext())
        {
            await Integration.Http.TestDataFixture.SeedProductionTaskAsync(db);
            await Integration.Http.TestDataFixture.SeedProductionTaskAsync(
                db,
                ProductionTaskStatus.Completed,
                new DateTimeOffset(2026, 12, 5, 8, 0, 0, TimeSpan.Zero),
                Integration.Http.TestDataFixture.CompletedTaskId);
        }

        using var response = await client.GetAsync("/Production/Index?status=Planned&plannedDate=2026-11-21");
        var content = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("TEST-ORDER-001", content);
        Assert.Contains("Planned", content);
        Assert.Contains(Integration.Http.TestDataFixture.TaskId.ToString(), content);
        Assert.DoesNotContain(Integration.Http.TestDataFixture.CompletedTaskId.ToString(), content);
    }

    [Fact]
    public async Task Current_month_returns_deterministic_json_without_storage()
    {
        await using var factory = new Integration.Http.TestWebApplicationFactory();
        using var client = factory.CreateAuthenticatedClient("Consulta");

        using var response = await client.GetAsync("/Production/CurrentMonth");
        var json = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("{\"year\":2026,\"month\":11}", json);
        AssertNoStore(response.Headers.CacheControl);
    }

    [Fact]
    public async Task Calendar_returns_partial_for_the_fixed_current_date_and_filter()
    {
        await using var factory = new Integration.Http.TestWebApplicationFactory();
        using var client = factory.CreateAuthenticatedClient("Consulta");
        await using (var db = factory.CreateDbContext())
        {
            await Integration.Http.TestDataFixture.SeedProductionTaskAsync(db);
        }

        using var response = await client.GetAsync("/Production/Calendar?status=Planned");
        var content = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("TEST-ORDER-001", content);
        AssertNoStore(response.Headers.CacheControl);
    }

    [Fact]
    public async Task Consulta_cannot_post_and_missing_antiforgery_is_rejected_without_changes()
    {
        await using var factory = new Integration.Http.TestWebApplicationFactory();
        using var client = factory.CreateAuthenticatedClient("Consulta");
        await using (var db = factory.CreateDbContext())
        {
            await Integration.Http.TestDataFixture.SeedProductionTaskAsync(db);
        }

        using var forbidden = await client.PostAsync(
            $"/Production/Advance?id={Integration.Http.TestDataFixture.TaskId}&action=start",
            new FormUrlEncodedContent([]));
        using var operatorClient = factory.CreateAuthenticatedClient("Operador");
        using var missingToken = await operatorClient.PostAsync(
            $"/Production/Advance?id={Integration.Http.TestDataFixture.TaskId}&action=start",
            new FormUrlEncodedContent([]));

        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, missingToken.StatusCode);
    }

    private static void AssertNoStore(CacheControlHeaderValue? cacheControl)
    {
        Assert.NotNull(cacheControl);
        Assert.True(cacheControl!.NoStore);
        Assert.Contains("no-store", cacheControl.ToString(), StringComparison.OrdinalIgnoreCase);
    }
}
