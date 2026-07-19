using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace MedicalSupplies.Mvc.ViewModels;

// View model de tao vat tu y te
public class SupplyCreateViewModel
{
    [Required(ErrorMessage = "SKU là bắt buộc.")]
    [RegularExpression(@"^[A-Z0-9\-]+$", ErrorMessage = "SKU chỉ gồm chữ in hoa, số và dấu -.")]
    public string Sku { get; set; } = "";

    [Required(ErrorMessage = "Tên vật tư là bắt buộc.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Tên vật tư phải từ 3 đến 100 ký tự.")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Nhóm vật tư không được để trống.")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Nhà cung cấp không được để trống.")]
    public string Supplier { get; set; } = "";

    [Range(1000, 100000000, ErrorMessage = "Giá phải từ 1.000 đến 100.000.000.")]
    public decimal UnitPrice { get; set; }

    [Range(0, 100000, ErrorMessage = "Tồn kho phải từ 0 đến 100.000.")]
    public int Quantity { get; set; }

    [Range(0, 10000, ErrorMessage = "Mức tồn tối thiểu không được âm.")]
    public int MinStock { get; set; }

    [Required(ErrorMessage = "Mã vạch không được để trống.")]
    [StringLength(50, ErrorMessage = "Mã vạch không được vượt quá 50 ký tự.")]
    public string Barcode { get; set; } = "";

    [StringLength(500, ErrorMessage = "Mô tả không vượt quá 500 ký tự.")]
    public string? Description { get; set; }

    public string? ImagePath { get; set; }

    [Display(Name = "Ảnh vật tư (.jpg, .png, .webp, tối đa 2MB)")]
    public IFormFile? ImageFile { get; set; }
}