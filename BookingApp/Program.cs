namespace BookingApp
{
    internal class Program
    {
        // Ansatte kan booke ett av tre møterom for et gitt tidsrom. En sentral del av systemet er å
        // sørge for at samme rom ikke kan bookes av to ulike personer i overlappende tidsrom.
        static void Main(string[] args)
        {
            var app = new App();
            app.Run();
        }
    }
}
