using System;
using System.Text;
using System.Globalization;


class Student
{
    // Private Fields
    private string fullName;
    private string course;
    private string subject;
    private string university;
    private string email;
    private string phoneNumber;

    private static int count = 0;
    public static int Count { get => count; }

    public string FullName { get => fullName; set => fullName = value; }
    public string Course { get => course; set => course = value; }
    public string Subject { get => subject; set => subject = value; }
    public string University { get => university; set => university = value; }
    public string Email { get => email; set => email = value; }
    public string PhoneNumber { get => phoneNumber; set => phoneNumber = value; }

    public Student(string fullName, string course, string subject, string university, string email, string phoneNumber)
    {
        this.fullName = fullName;
        this.course = course;
        this.subject = subject;
        this.university = university;
        this.email = email;
        this.phoneNumber = phoneNumber;
        count++; 
    }

    public Student(string fullName, string course) 
        : this(fullName, course, "", "", "", "") { }

    public Student() 
        : this("Unknown", "", "", "", "", "") { }

    // Display Method
    public string GetInfo()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine($" Student data ");
        sb.AppendLine($"name: {fullName}, cours: {course}, unvirsty: {university}");
        sb.AppendLine($"email: {email}, phone: {phoneNumber}");
        return sb.ToString();
    }
}


class Program7
{
    static void Main()
    {

        string textToReverse = "introduction";
        StringBuilder revers = new StringBuilder();
        for (int i = textToReverse.Length - 1; i >= 0; i--)
        {
            revers.Append(textToReverse[i]);
        }
        Console.WriteLine($"Original: {textToReverse}");
        Console.WriteLine($"Reversed: {revers}");

        Console.WriteLine(" UpperCasing");
        string text = "We are living in a <upcase>yellow submarine</upcase>. We don't have <upcase>anything</upcase> else.";
        while (text.Contains("<upcase>"))
        {
            int start = text.IndexOf("<upcase>");
            int end = text.IndexOf("</upcase>");

            string innerText = text.Substring(start + 8, end - (start + 8));
            text = text.Replace("<upcase>" + innerText + "</upcase>", innerText.ToUpper());
        }
        Console.WriteLine(text);

        Console.WriteLine("  DateTime Parsing & Addition");
        string dateInput = "24.01.2026 23:00:00";
        DateTime date = DateTime.ParseExact(dateInput, "d.M.yyyy H:m:s", CultureInfo.InvariantCulture);
        date = date.AddHours(6).AddMinutes(30);
        Console.WriteLine($"Original Date: 24.01.2026 23:00:00");
        Console.WriteLine($"New Date (+6h 30m): {date:dd.MM.yyyy HH:mm:ss}");


        
        Student s1 = new Student("Ahmed Ali", "CS121", "C#", "IUG", "ahmed@example.com", "0597631225");
        Student s2 = new Student("abd", "IUG");

        Console.WriteLine(s1.GetInfo());
        Console.WriteLine(s2.GetInfo());

        Console.WriteLine($"Total Students Created: {Student.Count}");
    }
}