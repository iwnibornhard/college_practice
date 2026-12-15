using Microsoft.EntityFrameworkCore;
using WinFormsApp1.Data;

namespace WinFormsApp1.Services
{
    public class EntityLoadService
    {
        private readonly IDbContextFactory<AppDbContext> _factory;
        public EntityLoadService(IDbContextFactory<AppDbContext> factory)
        {
            _factory = factory;
        }
    
        public async Task<List<T>> GetEntityAsync<T>() where T : class
        {
            using (var context = _factory.CreateDbContext())
            {
                return await context.Set<T>().ToListAsync();
            }
        }
    }
}
