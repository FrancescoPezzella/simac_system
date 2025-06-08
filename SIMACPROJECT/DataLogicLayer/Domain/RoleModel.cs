using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccessLayer.Domain
{
    public class RoleModel
    {
        [Key] // Primary key
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Auto-increment
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool StatusPageAccess { get; set; }
        public bool RolesPageAccess { get; set; }
        public bool HistoryPageAccess { get; set; }
        public bool AnalyticsPageAccess { get; set; }
        public bool NotificationsPageAccess { get; set; }
        public bool EditRoles { get; set; }
        public bool SendEmails { get; set; }
    }
}
