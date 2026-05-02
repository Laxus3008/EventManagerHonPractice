using ClassLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClassLibrary.Interface
{
    public interface iUserDetails
    {

        Task AddUser(UserDetails userDetail);
        Task EditUser(UserDetails userDetail);
        Task<UserDetails> GetUser(int id);
        Task<List<UserDetails>> GetUsersList();
    }
}
