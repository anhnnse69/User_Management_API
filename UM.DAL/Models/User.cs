using UM.DAL.Models.General;

namespace UM.DAL.Models
{
    public class User : EntityAuditBase<Guid>
    {
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
    }
}
