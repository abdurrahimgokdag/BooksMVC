using System.ComponentModel.DataAnnotations;
using CORE.Domain;

namespace APP.Domain;

public class Role : Record
{
    [Required, StringLength(25)]
    public string Name { get; set; } // Admin / User

    public List<UserRole> UserRoles { get; set; } = new(); // Navigation property
}