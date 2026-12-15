namespace VetClinic.Entities.Entities;

public class Species {
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public ICollection<Breed> Breeds { get; set; } = new List<Breed>();

    public ICollection<Pet> Pets { get; set; } = new List<Pet>();
}