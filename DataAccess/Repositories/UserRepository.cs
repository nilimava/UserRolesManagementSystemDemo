using Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public class UserRepository:IUserRepository
    {

        private readonly AppDbContext _context;
        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<User> GetByUsernameAsync(string username)
        {
            return await _context.Users
                .Include(u => u.Role)
                    .FirstOrDefaultAsync(u => u.Username == username);

        }

        public async Task AddAsync(User user)
        {
            await _context.Users.AddAsync(user);
        } 

        public async Task<List<User>> GetAllAsync()
        {
            return await _context.Users.AsNoTracking().Include(u => u.Role).ToListAsync();
        }
           

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
          
    }
}
