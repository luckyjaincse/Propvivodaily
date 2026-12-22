// int attendance =78;


// if (attendance >= 75)
// {
//     Console.WriteLine("Eligible for exam ");
// }
// else
// {
//     Console.WriteLine("Not eligible");
// }

// string status =(attendance>=75)?"Pass":"Detained";
// Console.WriteLine("You are " +status);



// for(int i = 1; i <= 3; i++)
// {
//     Console.WriteLine($"Attempt{i}");
// }


// var battery=10;
// while (battery > 0)
// {
//     Console.WriteLine($"Your battery percentage is {battery}");
//     battery--;
// }


// string[] squads ={"Quantum compilers ","Stark Stack","BinaryReader Marvels","Vibranium Core"};
// foreach(var squad in squads)
// {
//     Console.WriteLine(squad);
// }


var attempt=3;
start:
Console.Write("Enter your name :");
string?name=Console.ReadLine();
if (string.IsNullOrEmpty(name))
{
    attempt--;
    if (attempt == 0)
    {
        goto attemptCompleted ;
    }
    else
    {
        Console.WriteLine($"You have {attempt} attempt left");
    }
    goto start;

}
Year:
Console.Write("Enter your birth year(yyyy):");
int.TryParse(Console.ReadLine(),out int birthYear);


if (birthYear < 0)
{
    goto Year;
}

Console.WriteLine($"Hi {name}, you are roughly {DateTime.Now.Year - birthYear} year old.");
goto end;


attemptCompleted:
Console.WriteLine("Your attempts are completed,please try again later -- thank you ");


end:
Console.WriteLine("Thank you ");