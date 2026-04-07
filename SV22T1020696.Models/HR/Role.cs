namespace SV22T1020696.Models.HR
{
    /// <summary>
    /// Quyền (Role)
    /// </summary>
    public class Role
    {
        public string RoleID { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}