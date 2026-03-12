using Application.DTOs.Category;
using Application.UseCase.CategoryUseCase;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TodoListLegend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : ControllerBase
    {
        private readonly ListCategoryUseCase _listCategoryUseCase;
        private readonly CreateCategoryUseCase _createCategoryUseCase;
        private readonly DeleteCategoryUseCase _deleteCategoryUseCase;

        public CategoryController(
            ListCategoryUseCase listCategoryUseCase,
            CreateCategoryUseCase createCategoryUseCase,
            DeleteCategoryUseCase deleteCategoryUseCase)
        {
            _listCategoryUseCase = listCategoryUseCase;
            _createCategoryUseCase = createCategoryUseCase;
            _deleteCategoryUseCase = deleteCategoryUseCase;
        }

        /// <summary>
        /// Lấy danh sách category của user hiện tại (phân trang).
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetCategories([FromQuery] int skip = 0, [FromQuery] int take = 10)
        {
            var ownerId = User.Identity?.Name!;
            var categories = await _listCategoryUseCase.ExecuteAsync(skip, take, ownerId);
            var response = categories.Select(c => new CategoryResponse(
                c.Id,
                c.Name,
                c.Description,
                c.Items?.Count ?? 0
            ));
            return Ok(response);
        }

        /// <summary>
        /// Tạo mới một category cho user hiện tại.
        /// Giới hạn 10 category/ngày, không được trùng tên.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryRequest request)
        {
            var ownerId = User.Identity?.Name!;
            var category = await _createCategoryUseCase.ExecuteAsync(ownerId, request.CategoryName, request.Description);
            return CreatedAtAction(
                nameof(GetCategories),
                new CategoryResponse(category.Id, category.Name, category.Description, 0));
        }

        /// <summary>
        /// Xóa một category theo Id.
        /// Khi xóa category, tất cả Todo bên trong cũng bị xóa (cascade delete).
        /// </summary>
        [HttpDelete("{id:int}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            await _deleteCategoryUseCase.ExecuteAsync(id);
            return NoContent();
        }
    }
}

