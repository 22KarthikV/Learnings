public class Organization
{
    public string Name { get; set; }

    public List<Trainer> Trainers { get; } = new List<Trainer>(); // Organization has many Trainers
}
