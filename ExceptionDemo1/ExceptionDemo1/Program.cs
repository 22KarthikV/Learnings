namespace ExceptionDemo1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //accept two numbers to find the sum and display and repeat
            //numbers must be non zero and postitive even number

            bool flag = false;
            while (!flag)
            {
                try
                {
                    Console.WriteLine("Enter the first number");
                    int fno = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Enter the Second numbers ");
                    int sno = Convert.ToInt32(Console.ReadLine());

                    Calculate cl = new Calculate();
                    int sum = cl.Sum(fno , sno);
                    Console.WriteLine("The sum of two numbers is " + sum);


                    Console.WriteLine("Do you want to continue Y/N");
                    string ans = Console.ReadLine();
                    if (ans.ToUpper() == "Y")
                    {
                        flag = false;
                    }
                    else
                    {
                        flag = true;
                    }
                }
                catch(FormatException fe)
                {
                    Console.WriteLine(fe.Message);
                    Console.WriteLine("Please enter only Integer ");
                }
                catch(OverflowException oe)
                {

                    Console.WriteLine(oe.Message);
                    Console.WriteLine("Enter a small number");
                }
                
                catch(SimpleCalculatorException s)
                {
                    Console.WriteLine(s.Message);
                }
                catch (Exception ex) //catch all exception
                {
                    //Console.WriteLine(ex.Message); This prints the message sent by the user
                    //To display the real excpetion which we preseved , we can do the following

                    Console.WriteLine(ex.InnerException.Message);
                    
                }

                finally
                {
                    //Console.WriteLine("In the finally block");
                }
            }
        }
    }


    //backend code

    /// <summary>
    /// Performs simple calculations for valid inputs 
    /// </summary>
    class Calculate
    {

        //numbers must be non zero and postitive even number
        /// <summary>
        /// Calculates the sum of two valid input numbers
        /// </summary>
        /// <param name="a">First Positive Even Number</param>
        /// <param name="b">Second Positive Even Number</param>
        /// <returns></returns>
        /// <exception cref="SimpleCalculatorException"></exception>
        public int Sum(int a, int b)
        {
            if(a <= 0 || b <= 0)
            {
                //Console.WriteLine("Entered number is negative or Zero"); 
                // Instead of this , we can create a custom exception to output the exception

                //to throw the exception, create a object of the expetion and use 'throw' keyword
                //throw new ZeroOrNegativeInputException();

                //Instead of having many exceptions , we can just create a common exception to handle the entire module
                throw new SimpleCalculatorException("Number cannot be Negative or Zero");

            }

            if (a%2!=0 || b%2!=0)
            {
                throw new SimpleCalculatorException("Numbers have to be Even ");
            }

            CalculatorRepository cr = new CalculatorRepository();
            cr.Save($"{a} + {b} = {a+b}");
            return a + b;
        }
    }


    //Custom Exception for Zero or negative number
    class ZeroOrNegativeInputException : ApplicationException //Custom Exception always should inherit the ApplicationException
    {
        
    }
    
    //Custom Exception for Non Even number
    class NonEvenNumberException : ApplicationException //Always should inherit the ApplicationException
    {
        
    }

    class SimpleCalculatorException: ApplicationException
    {
        //crearting a default parameter
        SimpleCalculatorException()
        {

        }

        public SimpleCalculatorException(string msg):base(msg) 
        {
            //Simple Calculator does not have set method to pass the message as a parameter, therefore we have to pass the message to the base class and call the base class by using "base(msg)"
        }
    }


    //DAL LAYER
    /// <summary>
    /// Class to handle the Exception that occur while saving the file
    /// </summary>
    class CalculatorRepository
    {
        //Save the message to a File system or to a File
        public void Save(string msg)
        {
            try
            {
                File.WriteAllText("C:\\Users\\Karthik.V\\OneDrive - Consilio\\Documents\\Projects\\ExceptionDemo1\\save.txt", msg);

            }
            catch (Exception ex)
            {
                //In Backend Catch statement , we have to log the exception details
                // we have ready made framework to store the log 
                //nlog , serilog , log4net frameworks to log the exceptions
                //nuget.org can be used to download opensource programs

                //Try to convert it 
                //For debugging the exception, we have to preserve the original exception so we wrap the exception with the new exception and throw the new exception
                CalculatorRepositoryException cre = new CalculatorRepositoryException("Unable to save the result",ex);

                //throw the new exception
                throw cre;
            }

        }
    }

    //Custom Exception
    class CalculatorRepositoryException : ApplicationException
    {
        public CalculatorRepositoryException()
        {
            
        }

        public CalculatorRepositoryException(string msg):base(msg)
        {   

        }

        public CalculatorRepositoryException(string msg, Exception innerException): base(msg,innerException)// preserve the old exception
        {
            
        }
    }


}
