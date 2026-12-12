using System;
class Program
{
    static void Main(string[] args)
    {
        Address lectureAddress = new Address("123 Main Street", "New York", "NY", "USA");
        Address receptionAddress = new Address("456 Oak Avenue", "Los Angeles", "CA", "USA");
        Address outdoorAddress = new Address("789 Park Road", "Chicago", "IL", "USA");

        Lecture lecture = new Lecture("Ranch discipline.", "Send people to the ranch to make them better.", "January 15, 2027", "6:00 PM", lectureAddress, "Dr. Phil", 150);
        Reception reception = new Reception("Our third marriage reception!", "Come meet new people and pretend you remember their names.", "February 20, 2027", "7:00 PM", receptionAddress, "pleasecome@example.com");
        OutdoorGathering outdoor = new OutdoorGathering("Touch Grass", "You probably havn't been outside in a week. You know you need to.", "July 10, 2027", "2:00 PM", outdoorAddress, "Rainy");

        Event[] events = { lecture, reception, outdoor };

        foreach (Event e in events)
        {
            Console.WriteLine("STANDARD DETAILS");
            Console.WriteLine(e.GetStandardDetails());
            Console.WriteLine();
            Console.WriteLine("FULL DETAILS");
            Console.WriteLine(e.GetFullDetails());
            Console.WriteLine();
            Console.WriteLine("SHORT DESCRIPTION");
            Console.WriteLine(e.GetShortDescription());
            Console.WriteLine();
        }
    }
}
