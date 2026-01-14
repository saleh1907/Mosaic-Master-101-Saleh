using System.ComponentModel.DataAnnotations;

namespace Mosaic_Master_101.ViewModels.EmployeeViewModel;

public class EmployeeCreateVM
{
    [Required,MaxLength(256),MinLength(3)]
   
    public string Name { get; set; } = string.Empty;
    [Required,MaxLength(1024),MinLength(3)]
    public string Description { get; set; } = string.Empty;
    [Required]
    public int PositionId { get; set; }
    [Required]
    public IFormFile Image { get; set; } = null!;
}
