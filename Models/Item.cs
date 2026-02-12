using System.ComponentModel.DataAnnotations;

namespace inventory.Models;

public class Item
{
    public int Id { get; set; }
    public string? Name { get; set; }
    [DataType(DataType.Date)]
    public DateTime DateAdded { get; set; }
    public decimal Price { get; set; }
    public int Qty { get; set; }
    public List<string> Categories { get; set; }
    public int TotalSold { get; set; }

}