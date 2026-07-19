using System.ComponentModel.DataAnnotations;

namespace MedicalSupplies.Mvc.Models;

// Thong tin vat tu y te
public class Supply
{
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string Sku { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public int CategoryId { get; set; }

    public SupplyCategory? Category { get; set; }

    [Required]
    [StringLength(50)]
    public string Barcode { get; set; } = "0000000000000";

    [StringLength(150)]
    public string Supplier { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }

    public int MinStock { get; set; }

    public DateTime LastUpdatedAt { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsDeleted { get; set; }

    public string? ImagePath { get; set; }

    public DateTime? DeletedAt { get; set; }

    [Timestamp]
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
}