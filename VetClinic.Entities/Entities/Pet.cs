using VetClinic.Entities.Enums;

namespace VetClinic.Entities.Entities;

public class Pet {
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public PetSex Sex { get; set; }

    public int AgeInMonths { get; set; }

    public int OwnerId { get; set; }

    public Owner Owner { get; set; } = null!;

    public int SpeciesId { get; set; }

    public Species Species { get; set; } = null!;

    public int? BreedId { get; set; }

    public Breed? Breed { get; set; }

    public ICollection<Appointment> Appointments { get; set; }
        = new List<Appointment>();

    public ICollection<Visit> Visits { get; set; }
        = new List<Visit>();
}