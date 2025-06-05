using DataAccessLayer.Domain;

namespace BusinessLogicLayer.Results
{
    public class RolesResult : DefaultResult
    {
        public List<RoleModel> AllRoles { get; set; }
    }
}
