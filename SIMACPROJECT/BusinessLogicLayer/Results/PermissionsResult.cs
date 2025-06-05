using DataAccessLayer.Domain;

namespace BusinessLogicLayer.Results
{
    public class PermissionsResult : DefaultResult
    {
        public RoleModel RolePermissions { get; set; }
        public bool HasStatusPageAccess { get; set; }
        public bool HasRolesPageAccess { get; set; }
        public bool HasHistoryPageAccess { get; set; }
        public bool HasAnalyticsPageAccess { get; set; }
        public bool HasNotificationsPageAccess { get; set; }
        public bool CanEditRoles { get; set; }
        public bool CanSendEmails { get; set; }
    }
}
