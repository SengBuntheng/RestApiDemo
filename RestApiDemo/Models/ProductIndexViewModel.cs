using Microsoft.AspNetCore.Mvc.Rendering;
using RestApiDemo.Entities;

public class ProductIndexViewModel
{
    public IEnumerable<Product> Products { get; set; }
    public int? CategoryId { get; set; }
    public SelectList Categories { get; set; }
}
