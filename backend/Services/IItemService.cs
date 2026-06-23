using MonitorWatcher.Models;

namespace MonitorWatcher.Services;

public interface IItemService
{
    Task<IEnumerable<Item>> GetAllAsync();
    Task<Item?> GetByIdAsync(int id);
    Task<Item> CreateAsync(Item item);
    Task DeleteAsync(int id);
}
