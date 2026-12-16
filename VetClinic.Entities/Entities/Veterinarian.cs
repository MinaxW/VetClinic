namespace VetClinic.Entities.Entities;

public class Veterinarian {
    public int Id { get; set; }

    public string FullName { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string Email { get; set; } = null!;

    public ICollection<Specialization> Specializations { get; set; }
        = new List<Specialization>();

    public ICollection<Appointment> Appointments { get; set; }
        = new List<Appointment>();

    public ICollection<Visit> Visits { get; set; }
        = new List<Visit>();
}