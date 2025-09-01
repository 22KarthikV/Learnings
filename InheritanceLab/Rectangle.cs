namespace InheritanceLab
{
    //Rectangle class
    public class Rectangle : Ishape
    {
        public double Length { get; set; }
        public double Breadth { get; set; }


        public double CalculateArea()
        {
            return Length*Breadth;
        }
    }

}
