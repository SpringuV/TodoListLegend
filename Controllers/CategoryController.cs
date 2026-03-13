using Application.DTOs;
using Application.DTOs.Category;
using Application.UseCase.CategoryUseCase;
using Infrastructure.Authorization;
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
        public async Task<ActionResult<ApiResponse<PaginatedList<CategoryResponse>>>> GetCategories([FromQuery] int skip = 0, [FromQuery] int take = 10)
        {
            if (skip < 0) skip = 0;
            if (take <= 0) take = 10;

            var ownerId = User.FindFirst("sub")?.Value ?? string.Empty;
            var categories = await _listCategoryUseCase.ExecuteAsync(skip, take, ownerId);
            var categoryItems = categories.Select(c => new CategoryResponse(
                c.Id,
                c.Name,
                c.Description,
                c.Items?.Count ?? 0
            )).ToList();

            var pagedCategoryResponse = new PaginatedList<CategoryResponse>(
                categoryItems,
                categories.TotalCount,
                categories.PageIndex,
                categories.PageSize);

            var result = new ApiResponse<PaginatedList<CategoryResponse>>
            {
                Data = pagedCategoryResponse,
                Message = "Categories retrieved successfully"
            };
            return Ok(result);
        }

        /// <summary>
        /// Tạo mới một category cho user hiện tại.
        /// Giới hạn 10 category/ngày, không được trùng tên.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryRequest request)
        {
            var ownerId = User.FindFirst("sub")?.Value ?? string.Empty;
            var category = await _createCategoryUseCase.ExecuteAsync(ownerId, request.CategoryName, request.Description);
            return CreatedAtAction( // create at action sẽ trả về header location để client có thể lấy thông tin category vừa tạo
                nameof(GetCategories),
                new CategoryResponse(category.Id, category.Name, category.Description, 0));
        }

        /// <summary>
        /// Xóa một category theo Id.
        /// Khi xóa category, tất cả Todo bên trong cũng bị xóa (cascade delete).
        /// </summary>
        [HttpDelete("{id:int}")]
        [Authorize(Policy = Constants.POLICY_ADMIN_OR_USER)]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            await _deleteCategoryUseCase.ExecuteAsync(id);
            return NoContent();
        }
    }
}

