using VetClinic.Entities.Enums;

namespace VetClinic.Entities.Entities;

public class Appointment {
    public int Id { get; set; }

    public DateTime AppointmentDateTime { get; set; }

    public string? Reason { get; set; }

    public int PetId { get; set; }

    public Pet Pet { get; set; } = null!;

    public int VeterinarianId { get; set; }

    public Veterinarian Veterinarian { get; set; } = null!;

    public AppointmentStatus Status { get; set; }

    public Visit? Visit { get; set; }
}