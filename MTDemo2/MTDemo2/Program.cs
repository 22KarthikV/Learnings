using System.Diagnostics;

namespace MTDemo2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("No of cores: " + Environment.ProcessorCount);
            /*Console.WriteLine("Main is running in thread id " + Thread.CurrentThread.ManagedThreadId);
            *//*M1();
            M2();*//*
            //This runs in thread id 1 , ie the same thread for all

           *//* Parallel.Invoke(M1, M2);*/
            
            
            /* //Runs the methods in different threads

           
            Task t1 = new Task(M1);
            t1.Start();

            new Task(M2).Start();
            t1.Wait();*/

            //Running in sequence
            Console.WriteLine("Running seq ...");
            Stopwatch stopwatch = Stopwatch.StartNew();
            M1();
            M2();
            Console.WriteLine(stopwatch.ElapsedMilliseconds);
            stopwatch.Stop();

            //Running in parallel
            Console.WriteLine("Running in parallel");
            stopwatch.Restart();
            Parallel.Invoke(M1, M2);
            Console.WriteLine(stopwatch.ElapsedMilliseconds);
            stopwatch.Stop();

            //Running the loops in parallel
            stopwatch.Restart();
            Console.WriteLine("Running the loop in parallel");
            Parallel.Invoke(M11, M22);
            Console.WriteLine(stopwatch.ElapsedMilliseconds);

        }
        public static void M1()
        {
           //Console.WriteLine("M1 is running in thread id " + Thread.CurrentThread.ManagedThreadId);

            for (int i = 0; i<=10; i++)
            {
                Thread.Sleep(1000); //Sequential loop taking 10s
            }

            


        }
        public static void M2()
        {
            //Console.WriteLine("M2 is running in thread id " + Thread.CurrentThread.ManagedThreadId);
            for (int i = 0; i <= 10; i++)
            {
                Thread.Sleep(1000);
            }
        }

        //Running the data in parallel (Data Parallelism)
        //In .net we have a parallel for loop , and parallel foreach

        public static void M11()
        {
            //Console.WriteLine("M1 is running in thread id " + Thread.CurrentThread.ManagedThreadId);

            /*for (int i = 0; i <= 10; i++)
            {
                Thread.Sleep(1000); //Sequential loop taking 10s
            }*/
            //this utilizes the entire cores in the system
            ParallelOptions parallelOptions = new ParallelOptions();
            var pcount = Environment.ProcessorCount / 2;
            parallelOptions.MaxDegreeOfParallelism = pcount;

            Parallel.For(1, 11, parallelOptions,i => { Thread.Sleep(1000); }); //created a anonymous delegate

            



        }
        public static void M22()
        {
            //Console.WriteLine("M2 is running in thread id " + Thread.CurrentThread.ManagedThreadId);
            /*for (int i = 0; i <= 10; i++)
            {
                Thread.Sleep(1000);
            }*/

            //Specifying the number of processor cores to use
            ParallelOptions parallelOptions = new ParallelOptions();
            var pcount = Environment.ProcessorCount / 2;
            parallelOptions.MaxDegreeOfParallelism = pcount;
            Parallel.For(1, 11,parallelOptions, i => { Thread.Sleep(1000); });

        }


    }
}
