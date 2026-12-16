using AutoMapper;
using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Service;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace API_hm_3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService categoryService;
        private readonly IMapper _mapper;

        public CategoriesController(ICategoryService categoryService, IMapper _mapper)
        {
            this.categoryService = categoryService;
            this._mapper = _mapper;
        }

        // GET: api/<CategoriesController>
        [HttpGet]
        public async Task<IEnumerable<CategoryDTOResponse>> Get()
        {
            List<CategoryDTOResponse> categories = _mapper.Map<List<Category>, List<CategoryDTOResponse>>(await this.categoryService.GetAllCategories());
            return categories;
        }
    }
}
