using ModularCommerceApi.modules.inventory.models;

namespace ModularCommerceApi.modules.inventory.services;

public sealed class InventoryService : IInventoryService
{
    public InventorySummary GetSummary()
    {
        return new InventorySummary(
            "inventory",
            "Mengelola stok produk dan pergerakan inventory.",
            ["stock balance", "reserve stock", "stock movement"]);
    }
}
