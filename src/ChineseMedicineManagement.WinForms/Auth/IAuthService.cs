namespace ChineseMedicineManagement.WinForms.Auth
{
    public enum Role { SystemAdmin, PharmacyAdmin, Operator }

    public interface IAuthService
    {
        bool Login(string username, string password, out Role role, out string displayName);
    }
}
