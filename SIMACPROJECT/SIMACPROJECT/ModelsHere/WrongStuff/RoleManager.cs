namespace SIMACPROJECT.ModelsHere.WrongStuff
{
    // This is not used for anything, yet

    public class RoleManager
    {
        private List<string> _roles = new();

        public void AddRole(string role)
        {
            if (!_roles.Contains(role))
            {
                _roles.Add(role);
            }
        }

        public List<string> GetAllRoles()
        {
            return _roles;
        }

    }
}
