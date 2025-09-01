namespace InheritanceLab
{
    //Circle class
    public class Circle : Ishape
    {
        public double Radius { get; set; }


        public double CalculateArea()
        {
            return Math.PI*Radius*Radius;
        }
    }

}
