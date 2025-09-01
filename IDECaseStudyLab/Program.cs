namespace IDECaseStudyLab
{
    public class Program
    {
        static void Main(string[] args)
        {
            IDE ide = new IDE();
            ide.Languages.Add(new LangC());
            ide.Languages.Add(new LangCsharp());
            ide.Languages.Add(new LangJava());

            ide.Work();

        }
    }

    class OOLanguage
    {
        public string GetUnit() { return "Class"; }
        public string GetParadigm() { return "Object Oriented"; }
    }

    class Procedular
    {
        public string GetUnit() { return "Function"; }
        public string GetParadigm() { return "Procedural"; }
    }

    public interface ILanguage
    {
        public string GetUnit();
        public string GetParadigm();

        public string GetName();

    }

    

    class LangCsharp : OOLanguage, ILanguage
    {
        public string GetName() { return "CSharp"; }

    }
    
    class LangJava : OOLanguage, ILanguage 
    {
        public string GetName() { return "Java"; }
    }
    
    class LangC : Procedular, ILanguage 
    {
        
        public string GetName() { return "C Language"; }
    }

    class IDE
    {
        public List<ILanguage> Languages= new List<ILanguage>();

        public void Work()
        {
            foreach (ILanguage language in Languages)
            {
                Console.WriteLine();
                Console.WriteLine(language.GetName());
                Console.WriteLine(language.GetParadigm());
                Console.WriteLine(language.GetUnit());
                


                Console.WriteLine("-------------------------------");
            } 
        }
    }
}
