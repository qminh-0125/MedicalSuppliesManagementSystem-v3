using System.ComponentModel.DataAnnotations;

namespace MedicalSupplies.Mvc.Models;

public class SupplyCategory
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    public ICollection<Supply> Supplies { get; set; } = new List<Supply>();
}
