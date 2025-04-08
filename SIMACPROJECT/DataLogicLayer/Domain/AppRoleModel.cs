using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Enums;

namespace DataLogicLayer.Domain
{
    public class AppRoleModel
    {
        [Key] // Primary key
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Auto-increment
        public int Id { get; set; }
        public AppUserRole Name { get; set; } // I made this an ENUM! [F]
        public string Description { get; set; }

    }
}
