using ModularCommerceApi.modules.customer.models;

namespace ModularCommerceApi.modules.customer.services;

public interface ICustomerService
{
    CustomerSummary GetSummary();
}
