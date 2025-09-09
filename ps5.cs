using System;

class Program
{
    static void Main()
    {
        const double PI = 3.1416;

        Console.Write("Enter the radius of the circle: ");
        double radius = Convert.ToDouble(Console.ReadLine());

        Console.Write("Choose an option (A = Area, P = Perimeter, X = Exit): ");
        char choice = Char.ToUpper(Convert.ToChar(Console.ReadLine()));

        if (choice == 'A')
        {
            double area = PI * radius * radius;
            Console.WriteLine("The area of the circle is " + area);
        }
        else if (choice == 'P')
        {
            double perimeter = 2 * PI * radius;
            Console.WriteLine("The perimeter of the circle is " + perimeter);
        }
        else if (choice == 'X')
        {
            Console.WriteLine("Exiting program...");
        }
        else
        {
            Console.WriteLine("Invalid choice!");
        }
    }
}
