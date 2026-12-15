namespace VetClinic.Entities.Entities;
public class Owner {
    public int Id { get; set; }

    public string FullName { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string? Email { get; set; }

    public string? Address { get; set; }

    public ICollection<Pet> Pets { get; set; } = new List<Pet>();
}