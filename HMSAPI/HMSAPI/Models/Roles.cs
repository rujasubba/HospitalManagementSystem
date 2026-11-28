namespace HMSAPI.Models
{
    public static class Roles
    {
        public const string Admin = "Admin";
        public const string Doctor = "Doctor";
        public const string Receptionist = "Receptionist";
        public const string Patient = "Patient";

        // Anyone who registers on their own is a Patient.
        // Staff accounts are created by an Admin (POST api/auth/staff).
        public const string Default = Patient;

        public static readonly string[] Staff = { Admin, Doctor, Receptionist };
        public static readonly string[] All = { Admin, Doctor, Receptionist, Patient };
    }
}
