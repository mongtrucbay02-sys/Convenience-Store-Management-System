using System.ComponentModel.DataAnnotations;
using ConvenienceStore.Web.Data.Entities;

namespace ConvenienceStore.Web.Modules.Purchasing.Models;

/// <summary>Form thêm/sửa nhà cung cấp (NH-01, NH-02) và dòng hiển thị danh sách.</summary>
public sealed class SupplierInput
{
    public long Id { get; set; }
    public long Version { get; set; }
    [Required, StringLength(200)] public string Name { get; set; } = "";
    [Required, RegularExpression("^0[0-9]{9,10}$")] public string Phone { get; set; } = "";
    [StringLength(100)] public string? Contact { get; set; }
    [StringLength(100), EmailAddress] public string? Email { get; set; }
    [StringLength(255)] public string? Address { get; set; }
    [StringLength(14)] public string? TaxId { get; set; }
    [StringLength(500)] public string? Notes { get; set; }
}

public sealed record SupplierListRow(NhaCungCap Supplier, DateTime? LastReceipt);
