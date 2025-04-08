using System.ComponentModel.DataAnnotations.Schema;

namespace SIMACPROJECT.ModelsHere.Domain
{
    public class AppRoleManagerModel
    {
        [ForeignKey("AppUser")]
        public int User_Id { get; set; }
        [ForeignKey("User_Id")]
        public AppUserModel AppUser { get; set; }

        [ForeignKey("AppRole")]
        public int Role_Id { get; set; }
        [ForeignKey("User_Id")]
        public AppRoleModel AppRole { get; set; }

        // Not implemented, keep it for scalability
        [ForeignKey("AppProject")]
        public int Project_Id { get; set; }
        [ForeignKey("Project_Id")]
        public int AppProject { get; set; } = 1; // Default project ID


    }
}
