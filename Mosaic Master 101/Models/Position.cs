namespace Mosaic_Master_101.Models;

public class Position
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<Employee> Employees { get; set; } = [];

}
