
using System;
using System.Collections.Generic;
using System.Linq;



class Program
{
    public static void Main()
    {
        //Query 10th 

        //var studentService = new StudentService();

        //var result = studentService.CheckingConditions();

        //bool hasLowGpa = result.hasLowGpa;
        //bool isAllAreAdults = result.isAllAreAdults;

        //Console.WriteLine($"Has Low GPA: {hasLowGpa}");
        //Console.WriteLine($"Are All Students Adults: {isAllAreAdults}"). ;

        //Queryable 12
        //var result = studentService.RemoveDuplicates();

        //Console.WriteLine("Unique Departments:");

        //foreach (var department in result)
        //{
        //    Console.WriteLine(department);
        //}

        //Console.WriteLine("Program started");

        var studentService = new StudentService();
        var result = studentService.InnerJoin();



        ////Queryable 13
        //var result = studentService.GroupingData();

        //Console.WriteLine("Group by:");
        //Console.WriteLine($"Total groups: {result.Count}");

        //foreach (var group in result)
        //{
        //    Console.WriteLine($"Department: {group.Department}");
        //    Console.WriteLine($"Student Count: {group.StudentCount}");
        //    Console.WriteLine($"Average GPA: {group.AverageGPA}");
        //    Console.WriteLine("--------------------");
        //}

        //Console.WriteLine("Program completed");
        //Console.ReadKey();
    }
}

public class StudentService
{

    

    //In C#, a record is a special reference type (introduced in C# 9) 
    // designed primarily for storing immutable data with built-in value-based equality.
    // using a record saved us from writing 20+ lines of boilerplate class code just to 
    // hold student data.

    // Define a temp DTOs
    public record Student(int Id, string Name, string Department, int Age, double GPA);
    public record StudentGroupingData(string Department, int StudentCount, decimal AverageGPA);
    public record CourseEnrollment(int StudentId, string CourseName);

    public List<Student> GetStudents()
    {
        return
        [
            new(1, "Aarav",   "CS",   20, 8.9),
            new(2, "Priya",   "CS",   21, 9.4),
            new(3, "Rohan",   "ECE",  22, 7.2),
            new(4, "Ananya",  "MECH", 20, 8.1),
            new(5, "Vikram",  "CS",   23, 6.5),
            new(6, "Neha",    "ECE",  21, 8.9),
            new(7, "Kabir",   "MECH", 22, 7.8)
        ];
    }

    /// <summary>
    /// Query 8 - Safe Single Item Lookup - FirstOrDefault
    /// Goal: Find the first student in the "CIVIL" department without crashing if none exists.
    /// </summary>
    /// <returns>List of student</returns>
    //public Student? SafeSingleTimeRetrival()
    //{
    //    // Returns null instead of throwing InvalidOperationException (unlike .First())
    //    var students = GetStudents();
    //    return students.FirstOrDefault<Student>(
    //        s => s.Department == "CIVIL");
    //}

    //public Student? UniqueIdLookUp()
    //{
    //    var students = GetStudents();
    //    return students.SingleOrDefault(s => s.Id == 2);
    //}

    /// <summary>
    /// Query 10 - Checking Conditions (Any and All)
    /// Goal: Check if any student failed (GPA < 7.0) and whether all students are adults.
    /// </summary>
    /// <returns>Tuple values</returns>
    //public (bool hasLowGpa, bool isAllAreAdults) CheckingConditions()
    //{
    //    var students = GetStudents();

    //    bool hasLowGpa = students.Any(s => s.GPA < 7.0);        // true
    //    bool isAllAreAdults = students.All(s => s.Age >= 18);   // true

    //    return (hasLowGpa, isAllAreAdults);
    //}


    /// <summary>
    /// Query 12 - Remove Duplicates (Distinct / DistinctBy)
    /// Goal: List all unique departments offered.
    /// </summary>
    //public List<string> RemoveDuplicates()
    //{
    //    var students = GetStudents();

    //    return [.. students.Select(s => s.Department).Distinct()];

    //    // Or in modern .NET: 
    //    // return students.DistinctBy(s => s.Department);       
    //}





    /// <summary>
    /// Query 13 - Grouping Data (GroupBy)
    /// Goal: Group students by department and calculate the average GPA per department.
    /// </summary>
    /// <returns></returns>
    //public List<StudentGroupingData> GroupingData()
    //{
    //    var students = GetStudents();
    //    return [.. students.GroupBy(s => s.Department)
    //                       .Select(group => new StudentGroupingData(
    //                            group.Key,
    //                            group.Count(),
    //                            Convert.ToDecimal(Math.Round(group.Average(s => s.GPA), 2))
    //                       ))];
    //}



    //Query14
    public List<StudentCourse> InnerJoin()
    {
        // return students.Join(
        //         enrollments,
        //         student => student.Id,
        //         enrollment => enrollment.StudentId,
        //         (student, enrollment) => new
        //         {
        //             student.Name,
        //             enrollment.CourseName
        //         }).ToList();

        return [.. students.Join(
                enrollments,
                student => student.Id,
                enrollment => enrollment.StudentId,
                (student, enrollment) => new StudentCourse(student.Name, enrollment.CourseName))];
    }
}


    //public List<CourseEnrollment> GetCourseEnrollments()
    //{
    //    return new List<CourseEnrollment>
    //    {
    //        new(1, "Data Structures"),
    //        new(1, "Operating Systems"),
    //        new(2, "AI & ML"),
    //        new(3, "Digital Circuits"),
    //        new(6, "Embedded Systems")
    //    };
    //}

    /// <summary>
    /// test summary
    /// </summary>
    /// <returns></returns>
    //public List<Student> Pagination()
    //{
    //    var students = GetStudents();
    //    return [.. students
    //        .OrderByDescending(s => s.GPA)
    //        .Skip(1)
    //        .Take(2)];
    //}

    //public List<Student> FilterData()
    //{
    //    var students = GetStudents();
    // var csStudents = students.Where(s => s.Department == "CS");        
    //var csStudents = students.Where(s => s.Department == "CS" && s.GPA > 8.5);
    //var names = students.Select(s => s.Name);
    // var summaries = students.Select(s => new 
    // { 
    //     FullName = s.Name.ToUpper(), 
    //     IsHonors = s.GPA >= 8.5 
    // }).ToList();
    //return csStudents.ToList();
    // var sortedByDept = students.OrderBy(s => s.Department)
    //                            .ThenByDescending(s => s.GPA);

    //return new List<Student>();
}

//var list = new List<string>();

//var crash = list.FirstOrDefault();
