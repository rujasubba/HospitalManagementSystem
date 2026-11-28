using Microsoft.AspNetCore.Identity;

namespace HMSAPI.Models
{
    // IdentityUser already provides Id, Email, UserName, PasswordHash, lockout fields, etc.
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Set for self-registered patients: links this login to their row in the Patients table.
        // Null for staff accounts.
        public int? PatientId { get; set; }
        public Patient? Patient { get; set; }
    }
}
