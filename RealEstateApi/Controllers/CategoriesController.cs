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
        public IEnumerable<CategoryModel> Get()
        {
           return _dbContext.CategoriesDataTable;
        }

        // GET api/<CategoriesController>/5
        [HttpGet("{id}")]
        public CategoryModel Get(int id)
        {
            var categoryData = _dbContext.CategoriesDataTable.FirstOrDefault(x => x.Id == id);
                return categoryData;
        }

        // POST api/<CategoriesController>
        [HttpPost]
        public void Post([FromBody] CategoryModel category)
        {
            _dbContext.CategoriesDataTable.Add(category);
            _dbContext.SaveChanges();
        }

        // PUT api/<CategoriesController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] CategoryModel categoryObj)
        {
            var category = _dbContext.CategoriesDataTable.Find(id);
            category.Name = categoryObj.Name;
            category.ImageUrl = categoryObj.ImageUrl;
            _dbContext.SaveChanges();


        }

        // DELETE api/<CategoriesController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
           var categoryToDelete = _dbContext.CategoriesDataTable.Find(id);
            _dbContext.CategoriesDataTable.Remove(categoryToDelete);
            _dbContext.SaveChanges();
        }
    }
}
