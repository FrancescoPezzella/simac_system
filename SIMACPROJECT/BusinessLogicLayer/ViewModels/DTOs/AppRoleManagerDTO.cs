namespace BusinessLogicLayer.ViewModels.DTOs
{
    public class AppRoleManagerDTO
    {
        public int User_Id { get; set; }
        public string Username { get; set; }
        public int Role_Id { get; set; }
        public string RoleName { get; set; }
        public int Project_Id { get; set; }
        public string ProjectName { get; set; } = "Default Project";
    }
}
