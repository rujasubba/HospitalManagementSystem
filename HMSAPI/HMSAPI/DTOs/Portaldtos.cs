using System.ComponentModel.DataAnnotations;

namespace HMSAPI.DTOs
{
    // What a patient sends to book. There is no PatientId on purpose:
    // the server takes it from the logged-in account, so nobody can book as someone else.
    public class PortalBookingDto
    {
        public int DoctorId { get; set; }
        public int AppointmentTypeId { get; set; }
        public DateTime AppointmentDate { get; set; }

        [Required, StringLength(5)]
        public string TimeSlot { get; set; } = string.Empty; // "09:30"
    }

    // Deliberately minimal - patients don't get a doctor's phone, email or patient counts
    public class DoctorOptionDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Specialty { get; set; } = string.Empty;
    }

    public class AppointmentTypeOptionDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
