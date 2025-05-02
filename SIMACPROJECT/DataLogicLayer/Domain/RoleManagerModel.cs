using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccessLayer.Domain
{
    public class RoleManagerModel
    {
        // Composite PK
        [Key, Column(Order = 0)]
        public int User_Id { get; set; }

        [Key, Column(Order = 1)]
        public int Project_Id { get; set; }

        public int Role_Id { get; set; }

        // Navigation Property
        [ForeignKey("User_Id")]
        public AccountModel Account { get; set; }
        [ForeignKey("Role_Id")]
        public RoleModel Role { get; set; }
        //[ForeignKey("Project_Id")]
        //public int AppProject { get; set; } = 1; // Hasn't been implemented
    }
}
