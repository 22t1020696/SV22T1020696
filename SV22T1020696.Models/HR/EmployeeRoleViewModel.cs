using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SV22T1020696.Models.HR
{
    public class EmployeeRoleViewModel
    {
        public int EmployeeID { get; set; }
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public bool IsWorking { get; set; }

        public List<RoleItem> Roles { get; set; } = new List<RoleItem>();
    }

    public class RoleItem
    {
        public string RoleID { get; set; } = "";
        public string RoleName { get; set; } = "";
        public string? Description { get; set; }
        public bool IsSelected { get; set; }
    }
}
