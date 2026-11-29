using System.ComponentModel.DataAnnotations;

namespace Regen.Models.ViewModels.Admin;

public class EditCreditPackageViewModel
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int Credits { get; set; }

    [Range(0.01, double.MaxValue)]
    public decimal Amount { get; set; }

    [Required]
    public string Currency { get; set; } = "MYR";

    [Required]
    public string StripePriceId { get; set; } = string.Empty;
}