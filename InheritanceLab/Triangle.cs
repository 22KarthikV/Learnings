namespace InheritanceLab
{
    //Triangle Class
    public class Triangle : Ishape
    {
        public double B { get; set; }
        public double H { get; set; }



        public double CalculateArea()
        {
            return 0.5* B * H;
        }
    }

}
