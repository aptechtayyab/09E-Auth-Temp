using System.ComponentModel.DataAnnotations;

namespace AuthProject.Models.ViewModels
{
    public class RoleVM
    {
        public Guid RoleId { get; set; }
        [Required]
        public string RoleName { get; set; }
    }
}
