namespace HMSAPI.Models
{
    public class Users
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public Patient patients { get; set; }
        public int PatientId { get; set; }
    }
}
