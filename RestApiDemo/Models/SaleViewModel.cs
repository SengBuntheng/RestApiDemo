using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace RestApiDemo.ViewModels
{
    public class SaleViewModel
    {
        // --- Properties for the form ---
        public int CustomerId { get; set; }
        public int? Categories_id { get; set; } // Added this property to bind the filter selection
        public IEnumerable<SelectListItem> Customers { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> Categories { get; set; } = new List<SelectListItem>();

      
        public List<CartItem> Cart { get; set; } = new List<CartItem>();
    }

    // Represents a single item in the shopping cart on the sales page.
    public class CartItem
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string ImageUrl { get; set; }
    }
}

