using LapichkaShop.Common.BaseViewModels;
using LapichkaShop.Data.Entities;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace LapichkaShop.Areas.Admin.Models
{
    public class UserTableViewModel : BaseTableViewModel<ApplicationUser>
    {
        [DisplayName("Търси по име или имейл")]
        public string? Search { get; set; }
    }
}
