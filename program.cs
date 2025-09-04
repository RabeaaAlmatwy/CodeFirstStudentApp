using System;
using Microsoft.EntityFrameworkCore;

// Define the Student model
public class Student
{
    public int StudentId { get; set; }  // Primary key
    public string FirstName { get; set; }
    public string LastName { get; set; }
}

// Define the DbContext
public class StudentContext : DbContext
{
    public DbSet<Student> Students { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Use LocalDB - works on Windows
        optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=StudentDb;Trusted_Connection=True;");
    }
}

// Main program
class Program
{
    static void Main(string[] args)
    {
        using (var context = new StudentContext())
        {
            context.Database.EnsureCreated(); // Creates DB if it doesn't exist

            var student = new Student
            {
                FirstName = "John",
                LastName = "Doe"
            };

            context.Students.Add(student);
            context.SaveChanges();

            Console.WriteLine("Student added successfully!");
        }
    }
}
