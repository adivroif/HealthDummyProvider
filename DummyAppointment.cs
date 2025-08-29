using System.ComponentModel.DataAnnotations.Schema;

namespace HealthDummyProvider
    {
    public class DummyAppointment
        {
        public DateOnly Date { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public required string TreatmentName { get; set; }
        public required string PatientPassportId { get; set; }
        public required string DoctorName { get; set; }
        public int Duration { get; set; }
        public List<string>? Comments { get; set; } 
        }
    }
