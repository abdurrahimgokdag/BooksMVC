using CORE.Domain;

namespace APP.Domain;

public class UserRole : Record
{
    public int UserId { get; set; } // foreign key
    public User User { get; set; } // Navigation property

    public int RoleId { get; set; } // foreign key
    public Role Role { get; set; } // Navigation property
}