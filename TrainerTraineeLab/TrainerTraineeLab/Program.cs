using System;
using System.Collections.Generic;
using System.Linq;

// Example usage
class Program
{
    static void Main(string[] args)
    {
        Training training = new Training();
        Trainer trainer = new Trainer(); //Creating an object for trainer
        training.Trainer= trainer; // assigning the trainer object to the training 

        Organization organization = new Organization();
        trainer.Organization= organization;
        organization.Name = "Consilio";


        Console.WriteLine("Training Organization name :" + training.GetTrainingOrganizationName());

        Trainee t1 = new Trainee();
        Trainee t2 = new Trainee();
        Trainee t3 = new Trainee();
        Trainee t4 = new Trainee();
        Trainee t5 = new Trainee();
        Trainee t6 = new Trainee();

        training.Trainees.Add(t1);
        training.Trainees.Add(t2);
        training.Trainees.Add(t3);
        training.Trainees.Add(t4);
        training.Trainees.Add(t5);
        training.Trainees.Add(t6);

        Console.WriteLine("Trainees Count: " + training.GetNumOfTrainees());



        //training->course(add module)->module(add unit)->unit(set duration)
        Course course = new Course();
        training.Course = course;


        Module module1 = new Module();
        Module module2 = new Module();
        course.Modules.Add(module1);
        course.Modules.Add(module2);



        Unit unit1 = new Unit { Duration=40};
        Unit unit2 = new Unit { Duration=20};
        Unit unit3 = new Unit { Duration=10};
        module1.Units.Add(unit1);
        module1.Units.Add(unit2);
        module2.Units.Add(unit3);
        Console.WriteLine("Training Duration in Hours: "+ training.GetTrainingDurationInHrs());
        Console.ReadLine();

    }
}