using Microsoft.AspNetCore.Mvc;
using StockPilot.API.Models;

namespace StockPilot.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetProducts()
        {
            var products = new List<Product>
            {
                new Product
                {
                    ProductId = 1,
                    ProductName = "Coca-Cola 330ml",
                    SKU = "BEV001",
                    Description = "Canned soft drink",
                    Category = "Beverages",
                    CostPrice = 8.00m,
                    SellingPrice = 15.00m,
                    QuantityInStock = 100,
                    MinimumStockLevel = 20
                },

                new Product
                {
                    ProductId = 2,
                    ProductName = "Bottled Water 500ml",
                    SKU = "BEV002",
                    Description = "Still mineral water",
                    Category = "Beverages",
                    CostPrice = 4.00m,
                    SellingPrice = 10.00m,
                    QuantityInStock = 15,
                    MinimumStockLevel = 20
                }
            };

            return Ok(products);
        }
    }
}