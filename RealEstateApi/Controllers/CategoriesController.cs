using Microsoft.AspNetCore.Mvc;
using RealEstateApi.Data;
using RealEstateApi.Models;

namespace RealEstateApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        ApiDbContext _dbContext = new ApiDbContext();
        // GET: api/<CategoriesController>
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_dbContext.CategoriesDataTable);
           //return _dbContext.CategoriesDataTable;
        }

        // GET api/<CategoriesController>/5
        [HttpGet("{id}")]
        public IActionResult Get(int id) 
        //public CategoryModel Get(int id)
        {
            var categoryData = _dbContext.CategoriesDataTable.FirstOrDefault(x => x.Id == id);
            if (categoryData == null)
            {
                return NotFound();
            }
            else
            {
            return Ok(categoryData);
            }
        }

        // GET api/<Categories/GetSortCategories
        [HttpGet("[action]")]
        public IActionResult SortCategories()
        {
            return Ok(_dbContext.CategoriesDataTable.OrderByDescending(x => x.Name));
        }

        // POST api/<CategoriesController>
        [HttpPost]
        public IActionResult Post([FromBody] Category category)
        {
            _dbContext.CategoriesDataTable.Add(category);
            _dbContext.SaveChanges();
            return StatusCode(StatusCodes.Status201Created);
        }

        // PUT api/<CategoriesController>/5
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Category categoryObj)
        {
            var category = _dbContext.CategoriesDataTable.Find(id);
            if (category == null)
            {
                return NotFound("No record found against this ID" + id);
            }
            else
            {
                category.Name = categoryObj.Name;
                category.ImageUrl = categoryObj.ImageUrl;
                _dbContext.SaveChanges();
                return Ok("Record Updated Successfully");
            }
        }

        // DELETE api/<CategoriesController>/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
           var categoryToDelete = _dbContext.CategoriesDataTable.Find(id);
            if (categoryToDelete == null)
            {
                return NotFound("No record found against this ID" + id);
            }
            else
            {

                _dbContext.CategoriesDataTable.Remove(categoryToDelete);
                _dbContext.SaveChanges();
                return Ok("Record Deleted");
            }
        }
    }
}
