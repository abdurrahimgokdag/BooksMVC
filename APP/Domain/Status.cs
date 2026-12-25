using System.ComponentModel.DataAnnotations;
using CORE.Domain;

namespace APP.Domain;

public class Status : Record
{
    [Required, StringLength(10)]
    public string Title { get; set; } // Active / Inactive

    public List<User> Users { get; set; } = new(); // Navigation property
}