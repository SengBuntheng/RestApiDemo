using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Hosting;
using RestApiDemo.Entities;
using RestApiDemo.Interfaces.Services;
using System.Threading.Tasks;
using System.IO;
using RestApiDemo.ViewModels;
using System.Linq;

namespace RestApiDemo.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProductsController(
            IProductService productService,
            ICategoryService categoryService,
            IWebHostEnvironment webHostEnvironment)
        {
            _productService = productService;
            _categoryService = categoryService;
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: Products
        // This action has been updated to use your provided ProductIndexViewModel.
        public async Task<IActionResult> Index(int? categoryId, string? searchString)
        {
            var products = await _productService.GetProductsAsync(categoryId, searchString);
            var categories = await _categoryService.GetCategoriesAsync();

            var viewModel = new ProductIndexViewModel
            {
                Products = products,
                Categories = new SelectList(categories, "Id", "Name", categoryId),
                CategoryId = categoryId
            };

            return View(viewModel);
        }

        private async Task PopulateCategoriesDropDownList(object selectedCategory = null)
        {
            var categories = await _categoryService.GetCategoriesAsync();
            ViewBag.Categories = new SelectList(categories.AsEnumerable(), "Id", "Name", selectedCategory);
        }

        public async Task<IActionResult> Details(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null) return NotFound();
            return View(product);
        }

        public async Task<IActionResult> Create()
        {
            await PopulateCategoriesDropDownList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product, IFormFile? imageFile)
        {
            if (ModelState.IsValid)
            {
                if (imageFile != null)
                {
                    product.ImageUrl = await SaveImage(imageFile);
                }
                await _productService.CreateProductAsync(product);
                TempData["SuccessMessage"] = "Product created successfully!";
                return RedirectToAction(nameof(Index));
            }
            await PopulateCategoriesDropDownList(product.CategoryId);
            return View(product);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null) return NotFound();
            await PopulateCategoriesDropDownList(product.CategoryId);
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product, IFormFile? imageFile)
        {
            if (id != product.Id) return NotFound();

            // Manually fetch the existing ImageUrl if no new file is uploaded
            if (imageFile == null && !string.IsNullOrEmpty(product.ImageUrl))
            {
                var existingProduct = await _productService.GetProductByIdAsync(id);
                if (existingProduct != null)
                {
                    product.ImageUrl = existingProduct.ImageUrl;
                }
            }


            if (ModelState.IsValid)
            {
                if (imageFile != null)
                {
                    var existingProduct = await _productService.GetProductByIdAsync(id);
                    if (existingProduct != null && !string.IsNullOrEmpty(existingProduct.ImageUrl))
                    {
                        DeleteImage(existingProduct.ImageUrl);
                    }
                    product.ImageUrl = await SaveImage(imageFile);
                }

                await _productService.UpdateProductAsync(product);
                TempData["SuccessMessage"] = "Product updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            await PopulateCategoriesDropDownList(product.CategoryId);
            return View(product);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null) return NotFound();
            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product != null && !string.IsNullOrEmpty(product.ImageUrl))
            {
                DeleteImage(product.ImageUrl);
            }
            await _productService.DeleteProductAsync(id);
            TempData["SuccessMessage"] = "Product deleted successfully!";
            return RedirectToAction(nameof(Index));
        }

        private async Task<string> SaveImage(IFormFile imageFile)
        {
            string wwwRootPath = _webHostEnvironment.WebRootPath;
            string fileName = Path.GetFileNameWithoutExtension(imageFile.FileName);
            string extension = Path.GetExtension(imageFile.FileName);
            string uniqueFileName = $"{fileName}_{System.Guid.NewGuid()}{extension}";
            string path = Path.Combine(wwwRootPath, "images", "products", uniqueFileName);

            Directory.CreateDirectory(Path.GetDirectoryName(path)!);

            using (var fileStream = new FileStream(path, FileMode.Create))
            {
                await imageFile.CopyToAsync(fileStream);
            }

            return $"/images/products/{uniqueFileName}";
        }

        private void DeleteImage(string imageUrl)
        {
            if (string.IsNullOrEmpty(imageUrl)) return;
            string wwwRootPath = _webHostEnvironment.WebRootPath;
            string oldImagePath = Path.Combine(wwwRootPath, imageUrl.TrimStart('/'));
            if (System.IO.File.Exists(oldImagePath))
            {
                System.IO.File.Delete(oldImagePath);
            }
        }
    }
}


