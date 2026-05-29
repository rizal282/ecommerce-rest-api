using ModularCommerceApi.modules.inventory.models;

namespace ModularCommerceApi.modules.inventory.services;

public interface IInventoryService
{
    InventorySummary GetSummary();
}
