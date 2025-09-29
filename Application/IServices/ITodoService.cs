using Application.DTOs;

namespace Application.IServices
{
    public interface ITodoService
    {
        Task<TodoItemDTO> CreateTodoAsync(TodoItemDTO item);
        Task<TodoItemDTO?> GetTodoByIdAsync(int id);
        Task<IEnumerable<TodoItemDTO>> GetAllTodoAsync();
        Task UpdateTodoAsync(int id, TodoItemDTO item);
        Task DeleteTodoAsync(int id);
    }
}
