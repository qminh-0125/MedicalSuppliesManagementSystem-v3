using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MedicalSupplies.Mvc.ViewModels;

public class IssueCreateViewModel
{
    [Required(ErrorMessage = "Tên người/khoa nhận không được để trống")]
    [Display(Name = "Khoa/Phòng nhận")]
    public string RecipientName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn vật tư cần xuất")]
    [Display(Name = "Vật tư y tế")]
    public int SupplyId { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập số lượng")]
    [Range(1, 10000, ErrorMessage = "Số lượng xuất phải từ 1 đến 10,000")]
    [Display(Name = "Số lượng xuất")]
    public int Quantity { get; set; }

    public List<SelectListItem> SuppliesList { get; set; } = new();
}
