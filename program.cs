using System;

class Program
{
    static void Main(string[] args)
    {
        // Create first Employee object and assign properties
        Employee employee1 = new Employee()
        {
            Id = 101,
            FirstName = "Alice",
            LastName = "Smith"
        };

        // Create second Employee object and assign properties
        Employee employee2 = new Employee()
        {
            Id = 102,
            FirstName = "Bob",
            LastName = "Johnson"
        };

        // Compare the two Employee objects using the overloaded "==" operator
        if (employee1 == employee2)
        {
            Console.WriteLine("The two employees are equal.");
        }
        else
        {
            Console.WriteLine("The two employees are NOT equal.");
        }

        // Compare using the overloaded "!=" operator
        if (employee1 != employee2)
        {
            Console.WriteLine("The two employees are different.");
        }
        else
        {
            Console.WriteLine("The two employees are the same.");
        }

        // Keep console window open
        Console.ReadLine();
    }
}