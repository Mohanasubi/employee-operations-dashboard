using EmployeeDetailsProject.ContextClasses;
using EmployeeDetailsProject.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeDetailsProject.Repositories
{
    public class CustomViewRepository : ICustomViewRepository
    {
        private readonly AppDbContext _context;
        public CustomViewRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task SaveViewAsync(CustomView view)
        {
            _context.CustomViews.Add(view);
            await _context.SaveChangesAsync();
        }

        public async Task<List<CustomView>> GetViewsByUserAsync(string userName)
        {
            return await _context.CustomViews
                                 .Where(v => v.UserName == userName && v.Active)
                                 .ToListAsync();
        }

    }
}
