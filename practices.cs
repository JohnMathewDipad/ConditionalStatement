using System;

class Program
{
    static void Main(string[] args)
    {
        // Practice 01.1 - Check if number is even

        Console.WriteLine("Practice 01.1: Check if number is even");
        int number1 = 8;
        if (number1 % 2 == 0)
        {
            Console.WriteLine($"The number {number1} is even.");
        }
        Console.WriteLine();

        // Practice 01.2 - Positive or Negative

        Console.WriteLine("Practice 01.2: Positive or Negative");
        int number2 = -15;
        if (number2 >= 0)
        {
            Console.WriteLine($"The number {number2} is positive.");
        }
        else
        {
            Console.WriteLine($"The number {number2} is negative.");
        }
        Console.WriteLine();

        // Practice 01.3 - Age and Income Category

        Console.WriteLine("Practice 01.3: Categorize person");
        int age = 40;
        double income = 80000;

        if (age >= 25 && age <= 35 && income > 50000)
        {
            Console.WriteLine("Category: Young Professional");
        }
        else if (age >= 36 && age <= 55 && income > 70000)
        {
            Console.WriteLine("Category: Middle-Aged Professional");
        }
        else if (age >= 56 && income < 30000)
        {
            Console.WriteLine("Category: Senior Citizen");
        }
        else
        {
            Console.WriteLine("Category: Other");
        }
        Console.WriteLine();

        // Practice 01.4 - Exam Result using Ternary Operator

        Console.WriteLine("Practice 01.4: Exam Result");
        int score = 50;
        string result = (score >= 50) ? "Passed" : "Failed";
        Console.WriteLine($"Score: {score} -> {result}");
        Console.WriteLine();

        // Practice 01.5 - Circle Calculator

        Console.WriteLine("Practice 01.5: Circle Calculator");
        Console.Write("Enter radius of the circle: ");
        double radius = Convert.ToDouble(Console.ReadLine());

        Console.Write("Choose option (A=Area, P=Perimeter, X=Exit): ");
        char choice = Convert.ToChar(Console.ReadLine().ToUpper());

        switch (choice)
        {
            case 'A':
                double area = Math.PI * radius * radius;
                Console.WriteLine($"Area of circle = {area:F2}");
                break;

            case 'P':
                double perimeter = 2 * Math.PI * radius;
                Console.WriteLine($"Perimeter of circle = {perimeter:F2}");
                break;

            case 'X':
                Console.WriteLine("Exiting program...");
                break;

            default:
                Console.WriteLine("Invalid choice. Please run again.");
                break;
        }
    }
}
