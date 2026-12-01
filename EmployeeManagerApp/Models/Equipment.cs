using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagerApp.Models;

public class Equipment
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please enter an item name.")]
    [Display(Name = "Item name")]
    public string ItemName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter a category.")]
    [Display(Name = "Category")]
    public string Category { get; set; } = string.Empty;

    [Range(1, 500000, ErrorMessage = "Price must be between 1 and 500,000.")]
    [Display(Name = "Price")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }
}