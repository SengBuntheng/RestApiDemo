using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RestApiDemo.Entities;
using RestApiDemo.Interfaces.Services;
using RestApiDemo.ViewModels;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RestApiDemo.Controllers
{
    public class CreateSaleRequest
    {
        public int CustomerId { get; set; }
        public List<CartItem> Cart { get; set; }
    }

    public class SalesController : Controller
    {
        private readonly ISaleService _saleService;
        private readonly IProductService _productService;
        private readonly ICustomerService _customerService;
        private readonly ICategoryService _categoryService;

        public SalesController(ISaleService saleService, IProductService productService, ICustomerService customerService, ICategoryService categoryService)
        {
            _saleService = saleService;
            _productService = productService;
            _customerService = customerService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index()
        {
            var sales = await _saleService.GetSalesAsync();
            return View(sales);
        }

 
        public async Task<IActionResult> Create()
        {
            var customers = await _customerService.GetCustomersAsync();
            var categories = await _categoryService.GetCategoriesAsync();

            var viewModel = new SaleViewModel
            {
                Customers = customers.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name }),
                Categories = categories.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromBody] CreateSaleRequest request)
        {

            if (request.CustomerId <= 0 || request.Cart == null || request.Cart.Count == 0)
            {
                return BadRequest("Invalid sale data provided.");
            }

           
            var success = await _saleService.CreateSaleAsync(request.CustomerId, request.Cart);

            if (success)
            {
                return Ok(new { success = true, message = "Sale created successfully!" });
            }

            return BadRequest(new { success = false, message = "Failed to create sale. Please check product stock levels." });
        }

    
        [HttpGet]
        public async Task<IActionResult> GetProducts(int? categoryId)
        {
            var products = await _productService.GetProductsAsync(categoryId);
            return PartialView("_ProductListPartial", products);
        }

    }

}

