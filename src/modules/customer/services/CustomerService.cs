using ModularCommerceApi.modules.customer.models;

namespace ModularCommerceApi.modules.customer.services;

public sealed class CustomerService : ICustomerService
{
    public CustomerSummary GetSummary()
    {
        return new CustomerSummary(
            "customer",
            "Mengelola data pelanggan commerce.",
            ["customer profile", "customer status", "customer lookup"]);
    }
}
