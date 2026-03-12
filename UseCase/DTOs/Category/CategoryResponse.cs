namespace Application.DTOs.Category
{
    public record CategoryResponse(
        int Id,
        string Name,
        string Description,
        int TotalTodos
    );
}
