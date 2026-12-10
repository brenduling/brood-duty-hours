namespace Brood
{
    public static class Internship {
        public  static string BroodDetails(string name, string department, string role)
    {
        Console.WriteLine(" ");
        Console.WriteLine("=====Intern Profile=====");
        Console.WriteLine($"Brood Name: {name}\nDepartment: {department}\nRole: {role}");
        return $"{name},{department},{role}";
    }
    public static double CalculateHours(double hours, double dutyHours)
        {
            return hours-dutyHours;
            
        }
    }
}