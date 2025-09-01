using System.Globalization;

namespace SkillAssure
{
    class SkillAssuretrainingModel
    {

        //variables
        public string ClientName { get; set; }
        public Iteration Iteration1 { get; set; }
        public Iteration Iteration2 { get; set; }
        public Iteration Iteration3 { get; set; }


        public int GetTotalAssessmentsInTraining()
        {
            int count = 0;

            // count =
            // count 2 =
            // count 3 =
            // count = 1+2+3
            return Iteration1.Assessments.Count() + Iteration2.Assessments.Count() + Iteration3.Assessments.Count();
        }


    }

    class Iteration
    { 
        public int IterationNo { get; set; }
        
        public string Goal {  get; set; }
    
        public List<Assessment> Assessments { get; set; } = new List<Assessment>();

        public Course Course { get; set; }

    }

    class Course
    {
        public int CourseId { get; set; }

        public string Name { get; set; }

        public List<Assessment> Assessments { get; set; } = new List<Assessment> { };

    }

    class Assessment
    {
        public int AssessmentId { get; set; }
        public string Desc { get; set; }

        public int NoOfQuestions { get; set; }

        public DateOnly DtAssessment { get; set; }

        public int GetTotalMarks()
        {

        }

        public List<Question> Questions { get; set; } = new List<Question> { };



    }

    abstract class Question
    {
        public int Marks { get; set; }

    }

    class MCQQuestion : Question 
    {
        public string QuestionName { get; set; }
        public string Option1 { get; set; }
        public string Option2 { get; set; }
        public string Option3 { get; set; }
        public string Option4 { get; set; }
        public string RightOption { get; set; }
    }
    
    class HandsOnQuestion : Question
    {
        public string QuestionDesc { get; set; }

        public string ReferenceDocument { get; set; }

    }







    public class Program
    {
        static void Main(string[] args)
        {
            

            SkillAssuretrainingModel skillAssuretrainingModel = new SkillAssuretrainingModel();
            skillAssuretrainingModel.GetTotalAssessmentsInTraining();




        }
    }
}
