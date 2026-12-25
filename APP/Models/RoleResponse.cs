using CORE.Domain;
using System.ComponentModel;

namespace APP.Models
{
    public class RoleResponse : Record
    {
        [DisplayName("Role")]
        public string Name { get; set; }
    }
}