using System;

class Visitor
{
    public string FirstName="";
    public string LastName="";
    public string PurposeOfVisiting="";

    public DateOnly Date;
    public TimeOnly InTime;
    public TimeOnly OutTime;
    public string HouseNo="";

    public void DisplayInfo()
    {
        Console.WriteLine($"Name: {FirstName} {LastName} , House: {HouseNo} , Purpose: {PurposeOfVisiting}");
        Console.WriteLine($"Date: {Date} , In: {InTime} , Out: {OutTime}");
    }
}
class Program
{
    static Visitor[] visitors=new Visitor[100];
    static int count=0;

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\nSociety Visitor Management");
            Console.WriteLine("1.Add Visitor");
            Console.WriteLine("2. View Visitors");
            Console.WriteLine("3. Exit");
            int choice=GetInt("Choose an option 1-3: ");
            if (choice==1)
            {
                AddVisitor();
            }
            else if (choice==2)
            {
                ViewVisitors();
            }
            else if (choice==3)
            {
                break;
            }
            else
            {
                Console.WriteLine("not available try again");
            }
        }
    }
    static void AddVisitor()
    {
        if (count>=visitors.Length)
        {
            Console.WriteLine("Visitor log is full");
            return;
        }

        Visitor v = new Visitor();

        v.FirstName =GetRequiredString("Enter fisrt name:");
        v.LastName =GetRequiredString("Enter last name:  ");
        v.HouseNo =GetRequiredString("Enter House number ");
        v.PurposeOfVisiting =GetRequiredString("enter reason: ");
        v.Date = DateOnly.FromDateTime(DateTime.Now);
        v.InTime =TimeOnly.FromDateTime(DateTime.Now);
        v.OutTime =GetTime("Enter expected Out time (HH:mm): ");
        visitors[count] = v;


        count++;
        Console.WriteLine("visitor added successfully");
    }
    static void ViewVisitors()
    {
        if (count==0)
        {
            Console.WriteLine("0 visitor");
            return;
        }

        Console.WriteLine("\nVisitor List");
        for (int i = 0; i < count; i++)
        {
            visitors[i].DisplayInfo();
        }
    }
    static string GetRequiredString(string prompt)
    {
        string? value;
        do
        {
            Console.Write(prompt);
            value = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(value))
            {
                Console.WriteLine("Invalid try again");
            }
        }
        while (string.IsNullOrWhiteSpace(value));

        return value.Trim();
    }
    static int GetInt(string message)
    {
        int result;
        while (true)
        {
            Console.Write(message);
            if (int.TryParse(Console.ReadLine(), out result))
            {
                return result;
            }
            Console.WriteLine("Invalid write again no.");
        }
    }
    static TimeOnly GetTime(string message)
    {
        TimeOnly result;
        while (true)
        {
            Console.Write(message);
            if (TimeOnly.TryParse(Console.ReadLine(), out result))
            {
                return result;
            }
            Console.WriteLine("Invalid Please use-- HH:mm");
        }
    }
}
