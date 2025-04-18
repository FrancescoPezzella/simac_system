using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccessLayer.Domain
{
    public class LogModel
    {
        [Key]
        public int Id { get; set; }
        public string Action { get; set; }
        public DateTime LogTime { get; set; }

        // Foreign Key
        public int Account_Id { get; set; }

        // Navigation Property
        [ForeignKey("Account_Id")]
        public virtual AccountModel Account { get; set; }
    }
}