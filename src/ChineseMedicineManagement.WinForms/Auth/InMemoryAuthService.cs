using System.Collections.Generic;

namespace ChineseMedicineManagement.WinForms.Auth
{
    public class InMemoryAuthService : IAuthService
    {
        private readonly Dictionary<string, (string Password, Role Role, string DisplayName)> users =
            new Dictionary<string, (string, Role, string)>(System.StringComparer.OrdinalIgnoreCase)
        {
            { "admin", ("admin123", Role.SystemAdmin, "系统管理员") },
            { "pharm", ("pharm123", Role.PharmacyAdmin, "药房管理员") },
            { "user", ("user123", Role.Operator, "普通操作员") }
        };

        public bool Login(string username, string password, out Role role, out string displayName)
        {
            role = Role.Operator;
            displayName = string.Empty;
            if (users.TryGetValue(username, out var info) && info.Password == password)
            {
                role = info.Role;
                displayName = info.DisplayName;
                return true;
            }
            return false;
        }
    }
}
