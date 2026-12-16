using AutoMapper;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Service;
using DTOs;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace API_hm_3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService productService;
        private readonly IMapper _mapper;

        public ProductsController(IProductService productService, IMapper _mapper)
        {
            this.productService = productService;
            this._mapper = _mapper;
        }

        // GET: api/<ProductsController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDTOResponse>>> Get()
        {
            List<ProductDTOResponse> products = _mapper.Map<List<Product>, List<ProductDTOResponse>>(await this.productService.GetAllProducts());
            return products;
        }
    }
}
