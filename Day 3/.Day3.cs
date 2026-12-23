// Console.WriteLine("Hello, World! Myself Vaidehi");
// int attendance = 78;
//  if (attendance >=75)
// {
//     Console.WriteLine("Eligible for exam ");

// }
// else
// {
//     Console.WriteLine("Attendance shortage");
// }
// for (int i = 1; i<=3; i++)
// {
//     Console.WriteLine($"Attempt {i}");
// }
// var battery = 10;
// while (battery>0)
// {
//     Console.WriteLine($"Your battery percentage is {battery}");
//      battery--;
// }
// string[] squads = { "Quantum Compilers", "Stark Stack", "Binary Marvel","Vibranium Code"};
// foreach (var squad in squads)
// {
//     Console.WriteLine(squad);
// }
Console.Write("Enter your Name: ");
string? name = Console.ReadLine();

Console.Write("Enter your birth year: ");
int.TryParse(Console.ReadLine(), out int birthYear);
// string interpolation
Console.WriteLine($"Hi {name}, you are roughly {2026 - birthYear} years old.");
