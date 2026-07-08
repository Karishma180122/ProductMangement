using Microsoft.AspNetCore.Mvc;
using ProductManagementModel.Request.SubCategory;
using ProductManagementService.Interfaces;
using System.Threading.Tasks;

namespace ProductMangementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SubCategoriesController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public SubCategoriesController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var response = await _unitOfWork.SubCategoryService.GetAllAsync();
            return response.Success ? Ok(response) : BadRequest(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var response = await _unitOfWork.SubCategoryService.GetByIdAsync(id);
            return response.Success ? Ok(response) : NotFound(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] SubCategoryDto subCategoryDto)
        {
            var response = await _unitOfWork.SubCategoryService.AddAsync(subCategoryDto);
            return response.Success ? Ok(response) : BadRequest(response);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromForm] SubCategoryUpdateDto subCategoryUpdateDto)
        {
            if (id != subCategoryUpdateDto.Id)
            {
                return BadRequest("ID in URL does not match ID in body.");
            }
            var response = await _unitOfWork.SubCategoryService.UpdateAsync(subCategoryUpdateDto);
            return response.Success ? Ok(response) : BadRequest(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _unitOfWork.SubCategoryService.DeleteAsync(id);
            return response.Success ? Ok(response) : BadRequest(response);
        }
    }
}
