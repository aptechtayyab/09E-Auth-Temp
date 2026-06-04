using System.ComponentModel.DataAnnotations;

namespace AuthProject.Models
{
    public class Role
    {
        [Key]
        public Guid RoleId { get; set; } = Guid.NewGuid();
        public string RoleName { get; set; }
        public ICollection<User> Users { get; set; }
    }
}
