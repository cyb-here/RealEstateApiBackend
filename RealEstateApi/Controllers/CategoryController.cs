using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstateApi.Data;

namespace RealEstateApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {

        ApiDbContext _dbcontext = new ApiDbContext();

        [HttpGet]
        [Authorize]
        public IActionResult get() { 
            return Ok(_dbcontext.Categories);
        }
    }
}
