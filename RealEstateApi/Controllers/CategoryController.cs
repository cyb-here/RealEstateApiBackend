using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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
