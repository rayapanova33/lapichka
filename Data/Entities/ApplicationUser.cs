using LapichkaShop.Common.MetaData;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace LapichkaShop.Data.Entities
{
    [ModelMetadataType(typeof(ApplicationUserMetadata))]
    public class ApplicationUser: IdentityUser
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime RegistrationDate { get; set; }
        public ICollection<Adoption> AdoptionRequests { get; set; }
        public ICollection<Adoption> ProcessedRequests { get; set; }
        public ICollection<Application> Applications { get; set; }
    }
}
