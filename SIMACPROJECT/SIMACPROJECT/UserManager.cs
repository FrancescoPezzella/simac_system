using Microsoft.AspNetCore.Connections;

namespace SIMACPROJECT;

public class UserManager
{
    List<User> _users = new();

    public void AddUser(User user)
    {
        _users.Add(user);
    }

    public void RemoveUser(User user)
    {
        _users.Remove(user);
    }

    public User[] GetAllUsers()
    {
        return _users.ToArray();
    }
}