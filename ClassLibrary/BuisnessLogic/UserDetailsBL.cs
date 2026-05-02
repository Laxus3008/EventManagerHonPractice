using ClassLibrary.Interface;
using ClassLibrary.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClassLibrary.BuisnessLogic
{
    public class UserDetailsBL : iUserDetails
    {

        public readonly AppDb _appDb;

        public UserDetailsBL(AppDb appDb)
        {
            _appDb = appDb;
        }

        public async Task AddUser(UserDetails userDetail)
        {
            await _appDb.UserDetails.AddAsync(userDetail);
            await _appDb.SaveChangesAsync();
        }
        public async Task EditUser(UserDetails userDetail)
        {
            var user = await _appDb.UserDetails.FindAsync(userDetail.Id);
            if(user == null)
            {
                await _appDb.SaveChangesAsync();
            }
            else if(user != null)
            {
                user.FirstName = userDetail.FirstName;
                user.LastName = userDetail.LastName;
                user.EmailId = userDetail.EmailId;
                user.Password = userDetail.Password;
                user.IsActive = userDetail.IsActive;
                await _appDb.SaveChangesAsync();
            }
        }
        public async Task<UserDetails> GetUser(int id)
        {
            return await _appDb.UserDetails.FindAsync(id);
        }
        public async Task<List<UserDetails>> GetUsersList()
        {
            return await _appDb.UserDetails.AsNoTracking().ToListAsync();
        }
    }
}
