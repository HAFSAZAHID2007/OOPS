using InventoryBillingSystem.Admin_Login;

namespace InventoryBillingSystem.Admin
{
    internal class AdminService
    {
        public bool Login(AdminModel admin)
        {
            if (admin.Username == "admin" &&
                admin.Password == "admin123")
            {
                admin.Role = "Admin";
                return true;
            }

            if (admin.Username == "staff" &&
                admin.Password == "staff123")
            {
                admin.Role = "staff";
                return true;
            }

            return false;
        }
    }
}