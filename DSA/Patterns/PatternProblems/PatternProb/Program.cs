using System.Globalization;

namespace PatternProb
{
    public class Program
    {

        //Pattern Rules
        /*
            1. For the outer loop , count the number of rows
            2. For the Inner Loop, focus on the columns and somehow find a connection with the outer loop
            3. Print the pattern inside the Inner Loop
            4. Observe Symmetry in case of complex patterns [Optional]
         */
        public void AllStarPattern(int n)
        {
            Console.WriteLine("All stars patten");
            for (int i = 0; i < n; i++) //Outer loop for rows
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
        }

        public void StarPatten(int n)
        {

            /* 
             
                     --> outer loop - 4 (rows)
                     --> inner loop - 4 (columns)
             *        --> When ever i is 1, j is 1 .... i is same as j --> j=i
             * *
             * * *
             * * * * 
             
             */
            Console.WriteLine("Star pattern");
            for (int i = 0;i < n;i++)
            {
               
                for (int j = 0; j <= i; j++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
        }

        public void ReverseStarPattern(int n)
        {
            Console.WriteLine("Reverse Star Pattern");
            for (int i = n; i > 0; i--)
            {
                for (int j = 0; j < i; j++)
                {
                    Console.Write( "* ");
                }

                Console.WriteLine();
            }
        }

        public void TriangleStarPattern(int n)
        {
            Console.WriteLine("Triangle star problem with space");
            for (int i = 0; i < n; i++)
            {
                //space
                for(int space = n-i-1; space > 0; space--)
                {
                    Console.Write(" ");
                    
                }
                //star
                for (int star = 0; star <(2*i +1); star++)
                {
                    Console.Write("*");

                }
                //space
                for (int space = n - i - 1; space > 0; space--)
                {
                    Console.Write(" ");

                }
                Console.WriteLine();
            }
        }

        public void ReverseTriangleStarPattern(int n)
        {
            Console.WriteLine("Reverse Triangle star problem with space");
            for (int i = 0; i < n; i++)
            {
                //space
                for (int space = 0 ; space < i; space++)
                {
                    Console.Write(" ");

                }
                //star
                for (int star = 0; star < (2*n - (2*i +1)); star++)
                {
                    Console.Write("*");

                }
                //space
                for (int space = 0; space < i; space++)
                {
                    Console.Write(" ");

                }
                Console.WriteLine();
            }
        }

        public void MirrorTraingleStarPattern(int n)
        {
            Console.WriteLine("Mirror Triangle star pattern");
            for(int i = 0;i < n;i++)
            {
                //space
                for (int space = n - i - 1; space > 0; space--)
                {
                    Console.Write(" ");

                }
                //star
                for (int star = 0; star < (2 * i + 1); star++)
                {
                    Console.Write("*");

                }
                //space
                for (int space = n - i - 1; space > 0; space--)
                {
                    Console.Write(" ");

                }
                
                Console.WriteLine();
                if (i == n-1)
                {
                    for (int k = 0; k < n; k++)
                    {
                        //space
                        for (int space = 0; space < k; space++)
                        {
                            Console.Write(" ");

                        }
                        //star
                        for (int star = 0; star < (2 * n - (2 * k + 1)); star++)
                        {
                            Console.Write("*");

                        }
                        //space
                        for (int space = 0; space < k; space++)
                        {
                            Console.Write(" ");

                        }
                        Console.WriteLine();
                    }

                }
            }

        }

        public void SymmertyStarPattern(int n)
        {
            Console.WriteLine("Symmertry Star Pattern");
            for(int i = 1; i <=2*n-1; i++)
            {
                int star = i;
                if (i > n)
                {
                    star = 2 * n - i;
                }

                for (int j=1; j<= star; j++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
                
            }
        }

        public void ReverseNumberPattern(int n)
        {
            Console.WriteLine("Reverse Number Pattern");
            for (int i = n; i > 0; i--)
            {
                for (int j = 0; j < i; j++)
                {
                    Console.Write(j+1 + " ");
                }

                Console.WriteLine();
            }
        }

        public void BinaryNumberPattern(int n)
        {
            Console.WriteLine("Binary Number Pattern");
            int start = 1;
            for (int i = 0; i < n; i++)
            {
                if (i % 2 == 0)
                {
                    start = 1;
                }
                else
                {
                    start = 0;
                }
                for(int j = 0;j <= i; j++)
                {
                    Console.Write(start + " ");
                    start = 1 - start;
                }
                Console.WriteLine();

            }
            
        }

        public void IncreasingNumberPattern(int n)
        {
            Console.WriteLine("Increasing Number Pattern");
            int start = 1;
            for (int i = 1; i<= n; i++)
            {
                for( int j = 1; j <= i; j++ )
                {
                    Console.Write(start + " ");
                    start++;
                }
                Console.WriteLine();
            }
        }

        public void MirrorNumberPattern(int n)
        {
            Console.WriteLine("Mirror Number Pattern");
            for (int i = 1; i <= n; i++)
            {
                //Number
                for (int num = 1; num <= i; num++)
                {
                    Console.Write(num);
                }


                //Space
                for (int space = 0; space < (2*n - 2*i); space++)
                {
                    Console.Write(" ");
                }

                //Number
                for (int num = i; num >= 1; num--)
                {
                    Console.Write(num);
                }
                Console.WriteLine();
            }
        }
        public void NumberPattern(int n)
        {
            Console.WriteLine("Number Pattern");
            
            for (int i = 0; i < n;i++)
            {
                for (int j = 0;j <= i;j++)
                {
                    Console.Write(i+1 + " ");
                    
                }
                
                Console.WriteLine();
            }

        }

        public void NumberSeriesPattern(int n)
        {

            /*
             Logic here is to print the j value as many times as the i's value is 

             
             
             
             
             */
            Console.WriteLine("Number Series Pattern");

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j <= i; j++)
                {
                    Console.Write(j + 1 + " ");

                }

                Console.WriteLine();
            }

        }
        public void CharPattern(int n)
        {
            Console.WriteLine("Character Pattern");
            for (int i = 1; i <= n; i++)
            {
                for (char j = 'A'; j <'A'+ i; j++)
                {
                    Console.Write(j+ " ");
                }
                Console.WriteLine();
            }
        }

        public void ReverseCharPattern(int n)
        {
            Console.WriteLine("Reverse Character Pattern");
            for (int i = 0 ; i < n; i++)
            {
                for (char j = 'A' ; j <  'A'+ (n-i); j++)
                {
                    Console.Write(j + " ");

                }
                Console.WriteLine();
            }
        }



        static void Main(string[] args)
        {
            Program p = new Program();//Create the object of the class 

            Console.WriteLine("---------------------");

            p.AllStarPattern(5); //using the class object , call the method
            p.StarPatten(5);
            p.NumberSeriesPattern(5);
            p.NumberPattern(5);
            p.ReverseNumberPattern(5);
            p.ReverseStarPattern(5);
            p.TriangleStarPattern(5);
            p.ReverseTriangleStarPattern(5);
            p.MirrorTraingleStarPattern(5);
            p.SymmertyStarPattern(5);
            p.BinaryNumberPattern(5);
            p.MirrorNumberPattern(6);
            p.IncreasingNumberPattern(5);
            p.CharPattern(5);
            p.ReverseCharPattern(5);




            Console.WriteLine("---------------------");
            Console.Read();

        }
    }
}
