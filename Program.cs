using System.ComponentModel;
using System.Timers;

namespace Calculater
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region if statements
            //// double num1;
            ////double num2;
            //string answer;
            //double result=0;

            //Console.WriteLine("Good Morning Nourhan! New Day, New ambition!");
            //Console.WriteLine("Calculator Program");
            //Console.WriteLine("Enter Your First Number: ");

            ////if (int.TryParse(Console.ReadLine(),out int num1))
            ////{

            ////}
            //double.TryParse(Console.ReadLine(), out double num1); // من غير ما أحطه ف متغير أصلا لأنه كدة كدة الجزء التاني من الدالة بيحطه ف متغير
            ////num1 = Convert.ToInt32(Console.ReadLine());

            //Console.WriteLine("Enter Your Second Number: ");

            ////  num2 = Convert.ToInt32(Console.ReadLine());
            //double.TryParse(Console.ReadLine(), out double num2);

            //Console.WriteLine("Choose an Operation: \"a for adding, s for subtraction, m for multiplication and d for division\"");

            //answer = Console.ReadLine();

            //if (answer == "a")
            //{
            //    result = num1 + num2;
            //}

            //if (answer == "s")
            //{
            //    result = num1 - num2;
            //}

            //if (answer == "m")
            //{
            //    result = num1 * num2;
            //}

            //if (answer ==  "d" && num2 > 0)
            //{
            //   result = num1 / num2;
            //}

            //Console.WriteLine(result);
            #endregion

            #region switch
            //double num1, num2, result = 0;
            //string answer;

            //Console.WriteLine("Enter your first number: ");
            //double.TryParse(Console.ReadLine(), out num1);

            //Console.WriteLine("Enter Your Second Number: ");
            //double.TryParse(Console.ReadLine(), out num2);

            //Console.WriteLine("Choose an operation: (a/s/m/d)");
            //answer = Console.ReadLine();
            //switch(answer)
            //{
            //    case "a":
            //        result = num1 + num2;
            //        break;

            //    case "s":
            //        result = num1 - num2;
            //        break;

            //    case "m":
            //        result = num1 * num2;
            //        break;

            //    case "d":
            //        if (num2 == 0)
            //        {
            //            Console.WriteLine("Cannot divide on 0");
            //            return;
            //        }
            //        result = num1 / num2;
            //        break;

            //    default: Console.WriteLine("wrong operation!");return;
            //}
            //Console.WriteLine($"Result = {result}");

            #endregion

            #region Methods

            Console.WriteLine("Enter your first number: ");
            double.TryParse(Console.ReadLine(), out double num1);

            Console.WriteLine("Enter your second number: ");
            double.TryParse(Console.ReadLine(), out double num2);

            Console.WriteLine("Choose an operation : a/s/m/d");
            string op=Console.ReadLine();

            double result = 0; 

            switch (op)
            {
                case "a":
                    result = Add(num1, num2);
                    break;
                case "s":
                    result = sub(num1, num2);
                    break;
                case "m":
                    result = mul(num1, num2);
                    break;
                case "d":
                    div(num1, num2/*, result*/);
                       
                    break;
            }

            if (op == "d" && num2 == 0)
                return;
            Console.WriteLine( result);
            #endregion

        }

        static double Add(double num1, double num2)
        {
            return num1 + num2;
        }

        static double sub (double num1, double num2)
        {
            return num1 - num2;
        }

        static double mul(double num1, double num2)
        {
            return num1 * num2;
        }

        static double div(double num1, double num2/*, double result*/)
        {
            if (num2 == 0)
            {
                Console.WriteLine("Cannot divide on zero");
                return 0;
            }
            //result = num1 / num2;
            return num1/num2;
            
        }
    }
}
