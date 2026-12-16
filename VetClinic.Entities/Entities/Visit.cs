namespace VetClinic.Entities.Entities;

public class Visit {
    public int Id { get; set; }

    public DateTime VisitDate { get; set; }

    public string Diagnosis { get; set; } = null!;

    public int? AppointmentId { get; set; }

    public Appointment? Appointment { get; set; }

    public int PetId { get; set; }

    public Pet Pet { get; set; } = null!;

    public int VeterinarianId { get; set; }

    public Veterinarian Veterinarian { get; set; } = null!;
}