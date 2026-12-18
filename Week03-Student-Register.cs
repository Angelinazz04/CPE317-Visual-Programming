
using System;

public abstract class Person
{
    protected string name;
    
    public Person(string name)
    {
        this.name = name;
    }

    public abstract void Describe();
}

public delegate void MarkHandler(string message);


public struct CourseCode
{
    public string Code { get; set; }
    public int Credits { get; set; }
    public CourseCode(string code, int credits)
    {
        Code = code;
        Credits = credits;
    }
}

public class Student : Person
{
    private int mark;
    public event MarkHandler OnMarkAdded;
    public int Mark
    {
        get { return mark; }
        set
        {
            if (value >= 0 && value <= 100)
            {
                mark = value;
                OnMarkAdded?.Invoke(
                    name + " received mark: " + mark
                );
            }
            else
            {
                Console.WriteLine("Invalid mark! Enter 0-100.");
            }
        }
    }

    public CourseCode Course { get; set; }

    public Student(string name, CourseCode course)
        : base(name)
    {
        Course = course;
    }

    public override void Describe()
    {
        Console.WriteLine("Student: " + name);
        Console.WriteLine("Mark: " + mark);
        Console.WriteLine("Course: " + Course.Code);
        Console.WriteLine("Credits: " + Course.Credits);
    }
}

class Program
{
    static void Main(string[] args)
    {
        Student student1 = new Student(
            "Ahmed",
            new CourseCode("CPE317", 4)
        );

        Student student2 = new Student(
            "Sara",
            new CourseCode("CPE305", 3)
        );

        student1.OnMarkAdded += DisplayMessage;
        student2.OnMarkAdded += DisplayMessage;
        student1.Mark = 85;
        student2.Mark = 92;
        student1.Mark = 120;
        Console.WriteLine("\n--- Student Information ---");
        student1.Describe();
        Console.WriteLine();
        student2.Describe();
    }

    static void DisplayMessage(string message)
    {
        Console.WriteLine("Event: " + message);
    }
}
