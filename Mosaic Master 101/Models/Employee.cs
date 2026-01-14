using Microsoft.CodeAnalysis.Elfie.Diagnostics;

namespace Mosaic_Master_101.Models;

public class Employee
{
    public int Id { get; set; }
    public string Name { get; set; }=string.Empty;
    public string Description { get; set; }=string.Empty;
    
    public string ImagePath { get; set; }=string.Empty;

    public int PositionId { get; set; }
    public Position Position { get; set; } = null!;
}
