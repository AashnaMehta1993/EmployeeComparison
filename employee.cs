using System;

// Define the Employee class
public class Employee
{
    // Properties for Employee
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }

    // Overload the "==" operator to compare Employees by Id
    public static bool operator ==(Employee emp1, Employee emp2)
    {
        // If both are null, they are equal
        if (ReferenceEquals(emp1, null) && ReferenceEquals(emp2, null))
            return true;

        // If one is null, they are not equal
        if (ReferenceEquals(emp1, null) || ReferenceEquals(emp2, null))
            return false;

        // Compare the Id properties
        return emp1.Id == emp2.Id;
    }

    // Overload the "!=" operator to be consistent with "=="
    public static bool operator !=(Employee emp1, Employee emp2)
    {
        return !(emp1 == emp2);
    }

    // Override Equals method (best practice when overloading ==)
    public override bool Equals(object obj)
    {
        return this == obj as Employee;
    }

    // Override GetHashCode (best practice when overloading ==)
    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}
