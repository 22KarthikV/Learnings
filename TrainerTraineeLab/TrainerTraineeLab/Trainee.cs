public class Trainee
{
    public Trainer Trainer { get; set; } // Trainee has one Trainer

    public List<Training> Trainings { get; set; } = new List<Training>(); // Trainee has many Trainings
   
}
