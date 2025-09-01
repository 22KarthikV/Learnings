public class Training
{
    public Trainer Trainer {  set; get; } // Training has one Trainer
    public List<Trainee> Trainees { get; set; } = new List<Trainee>(); // Training has many trainee

    public Course Course { get; set; } // Trianig has one course

    public string GetTrainingOrganizationName()
    {
        //return Trainees[0].Trainer.Organization.Name;
        return Trainer.Organization.Name;
    }

    public int GetTrainingDurationInHrs()
    {
        int totDuration = 0;
        //for each module 
        foreach (Module module in Course.Modules )
        {
            //for each unit
            foreach (Unit unit in module.Units)
            {
                totDuration += unit.Duration;
            }
        }
        return totDuration;

    }

    public int GetNumOfTrainees()
    {
        return Trainees.Count;
    }

}
