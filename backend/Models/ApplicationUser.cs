
using Microsoft.AspNetCore.Identity;

namespace Meditate.Api.Models
{
    public class ApplicationUser : IdentityUser
    {
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public ICollection<UserPlan> UserPlans { get; set; } = new List<UserPlan>();
        public ICollection<DailyMeditation> DailyMeditations { get; set; } = new List<DailyMeditation>();
    }
}
