namespace MTDemo1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //M1();
            //M2();
            //Each of them are Run in sequntial

            //Using Task class to make it run in parallel
            /*Task t1 = new Task(M1);
            t1.Start();//Starting the task

           
            Task t2 = new Task(M2);
            t2.Start();




            t1.Wait();//Prevents the Main threads from dying 
            t2.Wait();*/

            //Using Parelle functiom
            Parallel.Invoke(M1, M2);  //It blocks te main method







        }

        public static void M1()
        {
            for(int i = 0; i < 1000; i++)
            {
                Console.WriteLine("M1: "+  i);
            }

        }
        public static void M2()
        {
            for(int i = 0; i < 100; i++)
            {
                Console.WriteLine("                  M2: "+  i);
            }

        }
    }
}
