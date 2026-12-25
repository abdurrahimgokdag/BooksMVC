using CORE.Domain;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace APP.Models
{
    public class RoleRequest : Record
    {
        [Required(ErrorMessage = "{0} is required!")]
        [StringLength(25, ErrorMessage = "{0} must be maximum {1} characters!")]
        [DisplayName("Role")]
        public string Name { get; set; }
    }
}