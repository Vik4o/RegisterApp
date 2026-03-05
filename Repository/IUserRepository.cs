using System;
using System.Collections.Generic;
using System.Text;

using RegisterSystem.Models;

namespace RegisterSystem.Repository;

public interface IUserRepository : IRepository<User>
{
    void Add(User user);

    User Login(string username, string password);

    bool UserExists(string username);
}
