namespace BookingApp;

public class Booking
{
    // Representerer én rombestilling. En booking skal minst inneholde:
    // Id – unik ID(heltall)
    // CustomerName – navn på personen som bestiller
    // Room – hvilket rom som bookes("Rom A", "Rom B" eller "Rom C")
    // Date – dato som DateOnly
    // Start – starttid som TimeOnly
    // End – sluttid som TimeOnly
    // Description – beskrivelse
    // Klassens interne data skal være innkapslet – felt skal ikke kunne endres direkte utenfra klassen.

    public int Id { get; }
    public string CustomerName { get; }
    public string Room { get; }
    public DateOnly Date { get; }
    public TimeOnly Start { get; }
    public TimeOnly End { get; }
    public string Description { get; }

    public Booking(int id, string customerName, string room, DateOnly date, TimeOnly start, TimeOnly end, string description)
    {
        Id = id;
        CustomerName = customerName;
        Room = room;
        Date = date;
        Start = start;
        End = end;
        Description = description;
    }
}