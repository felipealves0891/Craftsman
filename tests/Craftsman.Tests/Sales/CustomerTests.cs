using Craftsman.Domain.Sales.Entities;

namespace Craftsman.Tests.Sales;

public sealed class CustomerTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("  ")]
    public void Address_does_not_make_a_customer_name_optional(string? name)
    {
        Assert.Throws<ArgumentException>("name", () => new Customer(Guid.NewGuid(), name!, address: "Rua das Flores, 42"));
    }

    [Fact]
    public void Customer_with_address_requires_an_identity()
    {
        Assert.Throws<ArgumentException>("id", () => new Customer(Guid.Empty, "Ana Maria", address: "Rua das Flores, 42"));
    }

    [Fact]
    public void Rejected_contact_update_preserves_customer_name_and_address()
    {
        var customer = new Customer(Guid.NewGuid(), "Ana Maria", address: "Rua das Flores, 42");

        Assert.Throws<InvalidOperationException>(() => customer.UpdateContact("Outro Cliente", "555-0100", null));

        Assert.Equal("Ana Maria", customer.Name);
        Assert.Equal("Rua das Flores, 42", customer.Address);
        Assert.Null(customer.Phone);
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("  ", null)]
    [InlineData("  Rua das Flores, 42  ", "Rua das Flores, 42")]
    public void Address_is_optional_and_preserved_when_updating_contact(string? address, string? expected)
    {
        var customer = new Customer(Guid.NewGuid(), "Ana Maria", address: address);

        customer.UpdateContact("Ana Maria", "555-0100", null);

        Assert.Equal(expected, customer.Address);
    }
}
