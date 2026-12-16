namespace VetClinic.Entities.Entities;

public class Specialization {
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public ICollection<Veterinarian> Veterinarians { get; set; }
        = new List<Veterinarian>();
}