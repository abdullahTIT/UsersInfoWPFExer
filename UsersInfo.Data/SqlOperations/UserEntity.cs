using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UsersInfo.Core;

namespace UsersInfo.Data.SqlOperations
{
    public class UserEntity : IDataHelper<User>
    {
        private DBContext db;

        public UserEntity()
        {
            db = new DBContext();
        }
        public async Task AddAsync(User table)
        {
            await db.Users.AddAsync(table);
            await db.SaveChangesAsync();
        }

        public async Task EditAsync(User table)
        {
            db = new DBContext();
            db.Users.Update(table);
            await db.SaveChangesAsync();
        }

        public async Task<User> FindAsync(int ID) => await db.Users.FindAsync(ID);

        public async Task<List<User>> GetAllAsync()
        {
            return await db.Users.ToListAsync();
        }

        public async Task ReomveAsync(int ID)
        {
            var item = await FindAsync(ID);
            db.Users.Remove(item);
            await db.SaveChangesAsync();
        }

        public async Task<List<User>> SearchAsync(string Item)
        {
            return await db.Users.Where
            (x => x.Id.ToString() == Item
            || x.FullName.Contains(Item)
            || (x.Email != null && x.Email.Contains(Item))
            || (x.PhoneNumber != null && x.PhoneNumber.Contains(Item))).ToListAsync();
        }
    }
}
