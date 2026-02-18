using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Domain;
using Infrastructure;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var produtos = _context.Products.ToList();
            return Ok(produtos);
        }

        [HttpPost]
        public async Task<IActionResult> Set(string nome)
        {
            var novoProduto = new Product { Name = nome };

            _context.Products.Add(novoProduto);
            await _context.SaveChangesAsync();

            return Ok($"Sucesso! '{nome}' foi guardado no Docker.");
        }
    }
}
