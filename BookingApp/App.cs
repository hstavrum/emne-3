namespace BookingApp;

public class App
{
    private readonly BookingManager _manager = new BookingManager();

    public void Run()
    {
        while (true)
        {
            var choice = BookingConsole.AskForMenuChoice();
            var customerName = "";
            var room = "";
            var date = "";
            var startTime = "";
            var endTime = "";
            var description = "";

            switch (choice)
            {
                case "1":
                    BookingConsole.ShowBookings(_manager.GetAll());
                    break;
                case "2":
                    customerName = BookingConsole.AskForString("Bestillers navn");
                    room = BookingConsole.AskForString("Rom");
                    date = BookingConsole.AskForString("Dato");
                    startTime = BookingConsole.AskForString("Starttid");
                    endTime = BookingConsole.AskForString("Sluttid");
                    description = BookingConsole.AskForString("Beskrivelse");
                    BookingConsole.ShowMessage(_manager.AddBooking(customerName, room, date, startTime, endTime, description));
                    break;
                case "3":
                    var editIds = _manager.GetAllIds();
                    if (editIds.Count == 0)
                    {
                        BookingConsole.ShowMessage("Ingen bookinger å redigere.");
                        break;
                    }
                    var editId = BookingConsole.AskForId(editIds, "Rediger booking");
                    var existing = _manager.GetById(editId)!;
                    customerName = BookingConsole.AskForString("Bestillers navn", existing.CustomerName);
                    room = BookingConsole.AskForString("Rom", existing.Room);
                    date = BookingConsole.AskForString("Dato", existing.Date.ToString("yyyy-MM-dd"));
                    startTime = BookingConsole.AskForString("Starttid", existing.Start.ToString("HH:mm"));
                    endTime = BookingConsole.AskForString("Sluttid", existing.End.ToString("HH:mm"));
                    description = BookingConsole.AskForString("Beskrivelse", existing.Description);
                    BookingConsole.ShowMessage(_manager.EditBooking(editId, customerName, room, date, startTime, endTime, description));
                    break;
                case "4":
                    var deleteIds = _manager.GetAllIds();
                    if (deleteIds.Count == 0)
                    {
                        BookingConsole.ShowMessage("Ingen bookinger å slette.");
                        break;
                    }
                    var id = BookingConsole.AskForId(deleteIds, "Slett booking");
                    BookingConsole.ShowMessage(_manager.DeleteBooking(id)
                        ? $"Booking {id} slettet."
                        : "Fant ikke booking.");
                    break;
                case "0":
                    return;
                default:
                    BookingConsole.ShowMessage("Ugyldig valg. Prøv igjen.");
                    break;
            }
        }
    }
}