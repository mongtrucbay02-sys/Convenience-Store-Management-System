namespace ConvenienceStore.Web.Modules.Purchasing.Models;

/// <summary>Dữ liệu form lập phiếu nhập (NH-04) và thêm nhanh sản phẩm khi nhập.</summary>
public sealed record PurchaseLineInput(long ProductId, int Quantity, long UnitCost);
public sealed record QuickPurchaseProduct(string? Name, long CategoryId, string? Unit, long SalePrice);

public sealed class PurchaseReceiptInput
{
    public long Version { get; set; }
    public long SupplierId { get; set; }
    public string? SupplierDocument { get; set; }
    public List<PurchaseLineInput> Lines { get; set; } = [];
}
