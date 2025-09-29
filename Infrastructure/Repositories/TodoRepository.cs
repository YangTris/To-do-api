using Core.Entities;
using Core.Exceptions;
using Core.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class TodoRepository : ITodoRepository
    {
        private readonly ApplicationDbContext _context;

        public TodoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<TodoItem> CreateAsync(TodoItem item)
        {
            _context.TodoItems.Add(item);
            await _context.SaveChangesAsync();
            return item;
        }

        public async Task DeleteAsync(int id)
        {
            var item = await _context.TodoItems.FindAsync(id);
            if (item != null)
            {
                _context.TodoItems.Remove(item);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<TodoItem>> GetAllAsync()
        {
            return await _context.TodoItems.ToListAsync();
        }

        public Task<TodoItem?> FindByIdAsync(int id)
        {
            return _context.TodoItems.FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task UpdateAsync(TodoItem item)
        {
            var existing = await _context.TodoItems.FindAsync(item.Id);
            if (existing == null) throw new NotFoundException($"Update repository Id {item.Id} does not exist.");

            _context.Entry(existing).CurrentValues.SetValues(item);
            await _context.SaveChangesAsync();
        }
    }
}
