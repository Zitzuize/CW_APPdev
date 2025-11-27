using System;

namespace Main
{
    /// <summary>
    /// Base class representing a person in the system.
    /// Demonstrates encapsulation: common properties are defined here and reused by derived classes.
    /// </summary>
    public abstract class Person
    {
        // Unique identifier for each person record
        public Guid Id { get; set; }

        // Common data for all person types
        public string Name { get; set; }
        public string Telephone { get; set; }
        public string Email { get; set; }

        // Role indicates which derived type this instance represents
        public string Role { get; protected set; }

        protected Person()
        {
            Id = Guid.NewGuid();
        }

        // Polymorphism: derived classes provide their own detailed description
        public abstract string GetDetails();

        public override string ToString()
        {
            return $"{Name} ({Role})";
        }
    }

    /// <summary>
    /// Teacher class derives from Person and adds salary and two subject names.
    /// Demonstrates inheritance and specialization of the base class.
    /// </summary>
    public class Teacher : Person
    {
        public decimal Salary { get; set; }
        public string Subject1 { get; set; }
        public string Subject2 { get; set; }

        public Teacher()
        {
            Role = "Teacher";
        }

        public override string GetDetails()
        {
            return $"Salary: {Salary:C}, Subjects: {Subject1}, {Subject2}";
        }
    }

    /// <summary>
    /// Admin class derives from Person and adds salary, employment type and working hours.
    /// </summary>
    public class Admin : Person
    {
        public decimal Salary { get; set; }
        public bool IsFullTime { get; set; }
        public int WorkingHours { get; set; }

        public Admin()
        {
            Role = "Admin";
        }

        public override string GetDetails()
        {
            var type = IsFullTime ? "Full-time" : "Part-time";
            return $"Salary: {Salary:C}, {type}, Hours: {WorkingHours}";
        }
    }

    /// <summary>
    /// Student class derives from Person and stores three subject names.
    /// </summary>
    public class Student : Person
    {
        public string Subject1 { get; set; }
        public string Subject2 { get; set; }
        public string Subject3 { get; set; }

        public Student()
        {
            Role = "Student";
        }

        public override string GetDetails()
        {
            return $"Subjects: {Subject1}, {Subject2}, {Subject3}";
        }
    }
}
