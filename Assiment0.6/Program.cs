#region 
//using System;

//class Program
//{

//    enum Grade
//    {
//        A, B, C, D, F
//    }

//    static void Main()
//    {
//        int[] scores = new int[5];
//        for (int i = 0; i < scores.Length; i++)
//        {
//            Console.Write($"Enter score for student {i + 1}: ");
//            scores[i] = int.Parse(Console.ReadLine());
//        }



//        Console.WriteLine("\nStudent Results:");
//        for (int i = 0; i < scores.Length; i++)
//        {
//            Grade grade = GetGrade(scores[i]);
//            Console.WriteLine($"Student {i + 1}: Score = {scores[i]}, Grade = {grade}");
//        }


//        double avg = CalculateAverage(scores);

//        GetMinMax(scores, out int min, out int max);

//        Console.WriteLine($"\nAverage = {avg}");
//        Console.WriteLine($"Min = {min}");
//        Console.WriteLine($"Max = {max}");
//    }


//    static Grade GetGrade(int score)
//    {
//        if (score >= 90) return Grade.A;
//        else if (score >= 80) return Grade.B;
//        else if (score >= 70) return Grade.C;
//        else if (score >= 60) return Grade.D;
//        else return Grade.F;
//    }


//    static double CalculateAverage(int[] arr)
//    {
//        int sum = 0;
//        foreach (int x in arr)
//        {
//            sum += x;
//        }
//        return (double)sum / arr.Length;
//    }


//    static void GetMinMax(int[] arr, out int min, out int max)
//    {
//        min = arr[0];
//        max = arr[0];

//        foreach (int x in arr)
//        {
//            if (x < min) min = x;
//            if (x > max) max = x;
//        }
//    }
//} 
#endregion
#region 
//using Assiment0._6;
//using System;

//class Program
//{
//    static void Main()
//    {
//        Console.Write("Enter first number: ");
//        double a = double.Parse(Console.ReadLine());

//        Console.Write("Enter second number: ");
//        double b = double.Parse(Console.ReadLine());

//        Console.Write("Enter operation (+, -, *, /): ");
//        char op = Console.ReadKey().KeyChar;
//        Console.WriteLine();

//        double result = 0;

//        switch (op)
//        {
//            case '+':
//                result = Calculator.Add(a, b);
//                break;

//            case '-':
//                result = Calculator.Subtract(a, b);
//                break;

//            case '*':
//                result = Calculator.Multiply(a, b);
//                break;

//            case '/':
//                if (b != 0)
//                    result = Calculator.Divide(a, b);
//                else
//                {
//                    Console.WriteLine("Cannot divide by zero!");
//                    return;
//                }
//                break;

//            default:
//                Console.WriteLine("Invalid operation!");
//                return;
//        }

//        Console.WriteLine($"Result = {result}");
//    }
//}

//class Program 

//{

//    static void Main()
//    {
//        Console.Write("Enter first number: ");
//        double a = double.Parse(Console.ReadLine());

//        Console.Write("Enter second number: ");
//        double b = double.Parse(Console.ReadLine());

//        Console.Write("Enter operation (+, -, *, /): ");
//        char op = Console.ReadKey().KeyChar;
//        Console.WriteLine();

//        double result = 0;

//        switch (op)
//        {
//            case '+':
//                result = Calculator.Add(a, b);
//                break;

//            case '-':
//                result = Calculator.Subtract(a, b);
//                break;

//            case '*':
//                result = Calculator.Multiply(a, b);
//                break;

//            case '/':
//                if (b != 0)
//                    result = Calculator.Divide(a, b);
//                else
//                {
//                    Console.WriteLine("Cannot divide by zero!");
//                    return;
//                }
//                break;

//            default:
//                Console.WriteLine("Invalid operation!");
//                return;
//        }

//        Console.WriteLine($"Result = {result}");
//    }
//}
#endregion


#region MyRegion

using Assiment0._6;
using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter first number: ");
        double a = double.Parse(Console.ReadLine());

        Console.Write("Enter second number: ");
        double b = double.Parse(Console.ReadLine());

        Console.Write("Enter operation (+, -, *, /): ");
        char op = Console.ReadKey().KeyChar;
        Console.WriteLine();

        double result = 0;

        switch (op)
        {
            case '+':
                result = Calculator.Add(a, b);
                break;

            case '-':
                result = Calculator.Subtract(a, b);
                break;

            case '*':
                result = Calculator.Multiply(a, b);
                break;

            case '/':
                if (b != 0)
                    result = Calculator.Divide(a, b);
                else
                {
                    Console.WriteLine("Cannot divide by zero!");
                    return;
                }
                break;

            default:
                Console.WriteLine("Invalid operation!");
                return;
        }

        Console.WriteLine($"Result = {result}");
    }
}
#endregion