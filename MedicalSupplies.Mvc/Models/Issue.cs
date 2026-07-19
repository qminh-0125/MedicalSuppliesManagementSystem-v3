using System.ComponentModel.DataAnnotations;

namespace MedicalSupplies.Mvc.Models;

public class Issue
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string RecipientName { get; set; } = string.Empty;

    public DateTime IssueDate { get; set; } = DateTime.Now;

    public decimal TotalValue { get; set; }

    public ICollection<IssueItem> IssueItems { get; set; } = new List<IssueItem>();
}
