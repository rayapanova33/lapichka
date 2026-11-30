using Microsoft.AspNetCore.Mvc.Rendering;

namespace LapichkaShop.Data.Constants
{
    public static class UserRoles
    {
        public const string Admin = "Admin";
        public const string Employee = "Employee";
        public const string User = "User"; 
        
        public static List<SelectListItem> GetRolesList()
        {
            return new List<SelectListItem> {
                new SelectListItem {
                    Value = Employee,
                    Text = "Служител"
                },
                new SelectListItem {
                    Value = User,
                    Text = "Потребител"
                },
                };
        }
    }
}
