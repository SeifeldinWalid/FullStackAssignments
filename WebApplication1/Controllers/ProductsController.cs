using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : Controller
    {
        private static readonly List<Product> _products = new();
        private static int _nextId = 1;

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_products);
        }
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }
        [HttpPost]
        public IActionResult Create([FromBody] Product request)
        {
            var newProduct = new Product
            {
                Id = _nextId++,
                Name = request.Name,
                Price = request.Price
            };
            _products.Add(newProduct);
            return CreatedAtAction(nameof(GetById), new { id = newProduct.Id }, newProduct);
        }
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Product request)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            product.Name = request.Name;
            product.Price = request.Price;
            return Ok(product);
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            _products.Remove(product);
            return NoContent();
        }
        [HttpPatch("{id}")]
        public IActionResult Patch(int Id, [FromBody] Patch request)
        {
            if (string.IsNullOrEmpty(request?.Name))
            {
                return BadRequest("Product name is required.");
            }
            var product = _products.FirstOrDefault(p => p.Id == Id);
            if (product == null)
            {
                return NotFound();

            }
            product.Name = request.Name;
            return Ok(product);

        }
    }
}