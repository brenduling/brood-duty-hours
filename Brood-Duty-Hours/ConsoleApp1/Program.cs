using System;
using Brood;


Console.Write($"Enter your name: ");
string name =  Console.ReadLine() ?? "";
Console.Write("Enter your department: ");
string department = Console.ReadLine() ?? "";
Console.Write($"Enter your role: ");
string role = Console.ReadLine()?? "";

while(true){
Console.Write($"Enter your required number of hours: ");
if (!double.TryParse(Console.ReadLine(), out double hours)){
    Console.WriteLine($"A number input is expected.");
    continue;
}

Console.Write($"Enter your current duty hours: ");
if (!double.TryParse(Console.ReadLine(), out double dutyHours)){
    Console.WriteLine($"A number input is expected.");
    continue;
}

Internship.BroodDetails(name, department, role);

double remainingHours = Internship.CalculateHours(hours, dutyHours);

if(remainingHours < 0){
Console.WriteLine($"You reached your intended duty hours. Congratulations brood! You have {remainingHours} hours overtime.");
break;
}
    else
    {
        Console.WriteLine($"You remaining hours is {remainingHours} . Keep it up, Brood.");
        break;
    }
}


