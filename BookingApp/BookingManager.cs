namespace BookingApp;

public class BookingManager
{
    private static readonly string[] ValidRooms = ["Rom A", "Rom B", "Rom C"];

    // Administrerer listen over bookinger.
    private readonly List<Booking> _bookings = [];
    private readonly bool _useFile;

    public BookingManager() : this(useFile: true)
    {
    }

    public BookingManager(bool useFile)
    {
        _useFile = useFile;
        if (_useFile)
        {
            LoadFromFile();
        }
    }

    public List<Booking> GetAll() => _bookings;

    public Booking? GetById(int id) => _bookings.FirstOrDefault(b => b.Id == id);

    public List<int> GetAllIds()
    {
        return _bookings.Select(b => b.Id).ToList();
    }

    public bool HasOverlap(string room, DateOnly date, TimeOnly start, TimeOnly end, int? excludeId = null)
    {
        return _bookings.Any(b =>
            b.Id != excludeId &&
            b.Room.Equals(room, StringComparison.OrdinalIgnoreCase) &&
            b.Date == date &&
            start < b.End && b.Start < end);
    }

    public string AddBooking(string customerName, string room, string date,
        string startTime, string endTime, string description)
    {
        var validation = ValidateBookingInput(customerName, room, date, startTime, endTime);
        if (!validation.IsValid)
            return validation.Error;

        var newId = _bookings.Count > 0 ? _bookings.Max(b => b.Id) + 1 : 1;

        _bookings.Add(new Booking(
            newId,
            customerName.Trim(),
            validation.NormalizedRoom,
            validation.Date,
            validation.Start,
            validation.End,
            description));
        SaveToFile();
        return $"Booking added with ID: {newId}";
    }

    public bool DeleteBooking(int id)
    {
        if (_bookings.RemoveAll(b => b.Id == id) > 0)
        {
            SaveToFile();
            return true;
        }
        return false;
    }

    public string EditBooking(int id, string customerName, string room, string date,
        string startTime, string endTime, string description)
    {
        var index = _bookings.FindIndex(b => b.Id == id);
        if (index == -1)
            return "Booking not found.";

        var validation = ValidateBookingInput(customerName, room, date, startTime, endTime, excludeId: id);
        if (!validation.IsValid)
            return validation.Error;

        _bookings[index] = new Booking(
            id,
            customerName.Trim(),
            validation.NormalizedRoom,
            validation.Date,
            validation.Start,
            validation.End,
            description);
        SaveToFile();
        return $"Booking updated with ID: {id}";
    }

    private (bool IsValid, string Error, string NormalizedRoom, DateOnly Date, TimeOnly Start, TimeOnly End)
        ValidateBookingInput(string customerName, string room, string date, string startTime, string endTime, int? excludeId = null)
    {
        if (string.IsNullOrWhiteSpace(customerName))
            return (false, "Customer name cannot be empty.", "", default, default, default);

        var normalizedRoom = ValidRooms.FirstOrDefault(r => r.Equals(room.Trim(), StringComparison.OrdinalIgnoreCase));
        if (normalizedRoom is null)
            return (false, "Invalid room. Must be Rom A, Rom B, or Rom C.", "", default, default, default);

        if (!DateOnly.TryParse(date, out var parsedDate))
            return (false, "Invalid date format. Use YYYY-MM-DD.", "", default, default, default);

        if (!TimeOnly.TryParse(startTime, out var parsedStart))
            return (false, "Invalid start time format. Use HH:MM.", "", default, default, default);

        if (!TimeOnly.TryParse(endTime, out var parsedEnd))
            return (false, "Invalid end time format. Use HH:MM.", "", default, default, default);

        if (parsedEnd <= parsedStart)
            return (false, "End time must be after start time.", "", default, default, default);

        if (HasOverlap(normalizedRoom, parsedDate, parsedStart, parsedEnd, excludeId))
            return (false, $"Double booking: {normalizedRoom} is already booked on {parsedDate:yyyy-MM-dd} during this time.", "", default, default, default);

        return (true, "", normalizedRoom, parsedDate, parsedStart, parsedEnd);
    }

    private void LoadFromFile()
    {
        var bookings = BookingData.LoadFromFile();
        if (bookings is null) return;

        foreach (var b in bookings)
        {
            _bookings.Add(new Booking(
                b.Id,
                b.CustomerName,
                b.Room,
                b.Date,
                b.StartTime,
                b.EndTime,
                b.Description));
        }
    }

    private void SaveToFile()
    {
        if (!_useFile) return;

        var bookings = _bookings.Select(b => new BookingData
        {
            Id = b.Id,
            CustomerName = b.CustomerName,
            Room = b.Room,
            Date = b.Date,
            StartTime = b.Start,
            EndTime = b.End,
            Description = b.Description
        }).ToList();

        BookingData.SaveToFile(bookings);
    }
}