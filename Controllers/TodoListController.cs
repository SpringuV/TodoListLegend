using Application.DTOs.TodoList;
using Application.UseCase.TodoUseCase;
using Microsoft.AspNetCore.Mvc;

namespace TodoListLegend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoListController: ControllerBase
    {
        private readonly ListTodoItemUseCase _listTodoItemUseCase;
        private readonly CreateTodoListUseCase _createTodoListUseCase;
        private readonly DeleteTodoUseCase _deleteTodoUseCase;
        public TodoListController(ListTodoItemUseCase listTodoItemUseCase, CreateTodoListUseCase createTodoListUseCase, DeleteTodoUseCase deleteTodoUseCase)
        {
            _listTodoItemUseCase = listTodoItemUseCase;
            _createTodoListUseCase = createTodoListUseCase;
            _deleteTodoUseCase = deleteTodoUseCase;
        }

        [HttpGet("{idTodo:int}")]
        public async Task<ActionResult<TodoListItemResponse>> Get([FromRoute] int idTodo)
        {
            var todoItems = await _listTodoItemUseCase.ExecuteAsync(idTodo);
            var response = new TodoListItemResponse(
                idTodo,
                todoItems.Select(i => new TodoItemResponse(i.Title, i.Description, i.IsCompleted)).ToList());

            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] CreateTodoListRequest request)
        {
            var todo = await _createTodoListUseCase.ExecuteAsync(request.CategoryId, request.Name);
            return CreatedAtAction(nameof(Get), new { idTodo = todo.Id }, null);
        }

        [HttpDelete("{idTodo:int}")]
        public async Task<ActionResult> Delete([FromRoute] int idTodo)
        {
            await _deleteTodoUseCase.ExecuteAsync(idTodo);
            return NoContent();
        }
    }
}
