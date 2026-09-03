using Core.Entities;
using Core.Interfaces;
using Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController(IProductRepository _repo) : ControllerBase
    {
      
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<Product>>> GetProducts(string? brand, string? type, string? search, string? sort)
        {
            var allProducts = await _repo.GetProductsAsync(brand, type, search , sort);
            return Ok(allProducts);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Product>> GetProduct(int Id)
        {
            var Product = await _repo.GetProductByIdAsync(Id);

            if (Product == null) return NotFound("No Product Found");

            return Ok(Product); 
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct ([FromBody] Product product)
        {
            _repo.AddProduct(product);

           if(await _repo.SaveChangeAsync())
           {
                return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);

           }

            return BadRequest("Failed to create product");

        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteProduct (int id)
        {
            var DeleteProduct = await _repo.GetProductByIdAsync(id);
            if (DeleteProduct == null) return NotFound("Product To Delete Not Found");
             _repo.DeleteProduct(DeleteProduct);

            if(await _repo.SaveChangeAsync())
            {
                return NoContent();

            }

            return BadRequest("Failed to Delete product");
        }



        [HttpPut("{id:int}")]
        public async Task<ActionResult<Product>> UpdateProduct (int id , Product product)
        {
            if (product.Id != id || !ProductExist(id))
                return BadRequest("can not update this product");

            _repo.UpdateProduct(product);

            if (await _repo.SaveChangeAsync())
            {
                return NoContent();

            }

            return BadRequest("Failed to Update product");
        }

        [HttpGet("Types")]
        public async Task<ActionResult<IReadOnlyList<Product>>> GetType ()
        {
            return Ok(await _repo.GetTypesAsync());
        }

        [HttpGet("Brands")]
        public async Task<ActionResult<IReadOnlyList<Product>>> GetBrand ()
        {
            return Ok(await _repo.GetBrandsAsync());
        }


        private bool ProductExist (int  id) => _repo.ProductExists(id);
       
    }
}
