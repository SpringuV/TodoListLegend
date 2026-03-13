namespace Application.DTOs.TodoList
{
    public record TodoItemResponse(string Title, string Description, bool IsCompleted);
}
