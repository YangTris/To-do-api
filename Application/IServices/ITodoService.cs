using Application.DTOs;

namespace Application.IServices
{
    public interface ITodoService
    {
        Task<TodoItemDTO> AddAsync(TodoItemDTO item);
        Task<TodoItemDTO?> GetByIdAsync(int id);
        Task<IEnumerable<TodoItemDTO>> GetAllAsync();
        Task UpdateAsync(int id, TodoItemDTO item);
        Task DeleteAsync(int id);
    }
}
