public class Trainer
{

    public Organization Organization { get; set; } // trainer has one Organization
    public List<Trainee> Trainees { get; set; } = new List<Trainee>(); // Trianer has many trainees
    public List<Training> Trainings { get; set; } = new List<Training>(); //Trainer has many Trainings


    
}
