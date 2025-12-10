using DAL.Data;
using DAL.Entities;
using DAL.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories
{
    public class GuestRepository : GenericRepository<Guest>, IGuestRepository
    {
        public GuestRepository(HotelContext context) : base(context)
        {
        }

        public async Task<bool> ExistsAsync(string phoneNumber)
        {
            return await _dbSet.AnyAsync(g => g.Phone == phoneNumber);
        }

        public async Task<Guest> GetByEmailAsync(string email)
        {
            return await _dbSet.FirstOrDefaultAsync(g => g.Email == email);
        }

        public async Task<Guest> GetByPhoneAsync(string phoneNumber)
        {
            return await _dbSet.FirstOrDefaultAsync(g => g.Phone == phoneNumber);
        }
    }
}
