using Application.DTOs;
using Application.IServices;
using Core.Entities;
using Core.Exceptions;
using Core.IRepositories;

namespace Application.Services
{
    public class TodoService : ITodoService
    {
        private readonly ITodoRepository _todoRepository;
        public TodoService(ITodoRepository todoRepository)
        {
            _todoRepository = todoRepository;
        }

        private static TodoItemDTO MapToDTO(TodoItem item)
        {
            if (item == null) return null;
            return new TodoItemDTO
            {
                Id = item.Id,
                Title = item.Title,
                IsCompleted = item.IsCompleted,
                CreatedAt = item.CreatedAt,
                UpdatedAt = item.UpdatedAt
            };
        }

        public async Task<TodoItemDTO> CreateTodoAsync(TodoItemDTO item)
        {
            if (string.IsNullOrEmpty(item.Title))
                throw new BadRequestException("Title cannot be empty.");

            var todoItem = new TodoItem
            {
                Title = item.Title,
                IsCompleted = item.IsCompleted,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            var addedItem = await _todoRepository.CreateAsync(todoItem);
            return MapToDTO(addedItem);
        }

        public async Task DeleteTodoAsync(int id)
        {
            var existingItem = await _todoRepository.FindByIdAsync(id);
            if (existingItem == null)
                throw new NotFoundException($"Todo item with Id {id} does not exist.");

            await _todoRepository.DeleteAsync(existingItem);
        }

        public async Task<IEnumerable<TodoItemDTO>> GetAllTodoAsync()
        {
            var items = await _todoRepository.GetAllAsync();
            return items.Select(x => MapToDTO(x));
        }

        public async Task<TodoItemDTO?> GetTodoByIdAsync(int id)
        {
            var item = await _todoRepository.FindByIdAsync(id);
            return MapToDTO(item);
        }

        public async Task UpdateTodoAsync(int id, TodoItemDTO item)
        {
            var existingItem = await _todoRepository.FindByIdAsync(id);
            if (existingItem == null)
                throw new NotFoundException($"Todo item with Id {id} does not exist.");

            existingItem.Title = item.Title;
            existingItem.IsCompleted = item.IsCompleted;
            existingItem.UpdatedAt = DateTime.UtcNow;

            await _todoRepository.UpdateAsync(existingItem);
        }
    }
}
