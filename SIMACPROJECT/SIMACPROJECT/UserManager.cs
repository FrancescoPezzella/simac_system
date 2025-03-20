using Microsoft.AspNetCore.Connections;

namespace SIMACPROJECT;

public class UserManager
{
    List<UserModel> _users = new();

    public void AddUser(UserModel user)
    {
        _users.Add(user);
    }

    public void RemoveUser(UserModel user)
    {
        _users.Remove(user);
    }

    public UserModel[] GetAllUsers()
    {
        return _users.ToArray();
    }

    public UserModel GetUserByUsername(string username)
    {
        return _users.FirstOrDefault(u => u.Name == username);
    }

}