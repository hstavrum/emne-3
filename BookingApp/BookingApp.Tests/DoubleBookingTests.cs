namespace BookingApp.Tests;

public class DoubleBookingTests
{
    private static BookingManager CreateManagerWithSampleBooking()
    {
        var manager = new BookingManager(useFile: false);
        manager.AddBooking("Kari Nordmann", "Rom A", "2025-01-15", "09:00", "10:00", "Morgenmøte");
        return manager;
    }

    [Fact]
    public void AddBooking_ExactSameSlot_IsRejected()
    {
        var manager = CreateManagerWithSampleBooking();

        var result = manager.AddBooking("Ola Hansen", "Rom A", "2025-01-15", "09:00", "10:00", "Konflikt");

        Assert.StartsWith("Double booking:", result);
        Assert.Single(manager.GetAll());
    }

    [Theory]
    [InlineData("09:30", "10:30")] // Overlaps end of existing
    [InlineData("08:30", "09:30")] // Overlaps start of existing
    [InlineData("08:00", "11:00")] // Encloses existing
    [InlineData("09:15", "09:45")] // Inside existing
    public void AddBooking_OverlappingSlot_IsRejected(string start, string end)
    {
        var manager = CreateManagerWithSampleBooking();

        var result = manager.AddBooking("Ola Hansen", "Rom A", "2025-01-15", start, end, "Overlapp");

        Assert.StartsWith("Double booking:", result);
        Assert.Single(manager.GetAll());
    }

    [Theory]
    [InlineData("08:00", "09:00")] // Ends right when existing starts
    [InlineData("10:00", "11:00")] // Starts right when existing ends
    public void AddBooking_BackToBackSameRoom_IsAllowed(string start, string end)
    {
        var manager = CreateManagerWithSampleBooking();

        var result = manager.AddBooking("Ola Hansen", "Rom A", "2025-01-15", start, end, "Tilgrensende");

        Assert.StartsWith("Booking added", result);
        Assert.Equal(2, manager.GetAll().Count);
    }

    [Fact]
    public void AddBooking_SameTimeDifferentRoom_IsAllowed()
    {
        var manager = CreateManagerWithSampleBooking();

        var result = manager.AddBooking("Ola Hansen", "Rom B", "2025-01-15", "09:00", "10:00", "Annet rom");

        Assert.StartsWith("Booking added", result);
        Assert.Equal(2, manager.GetAll().Count);
    }

    [Fact]
    public void AddBooking_SameRoomDifferentDate_IsAllowed()
    {
        var manager = CreateManagerWithSampleBooking();

        var result = manager.AddBooking("Ola Hansen", "Rom A", "2025-01-16", "09:00", "10:00", "Annen dag");

        Assert.StartsWith("Booking added", result);
        Assert.Equal(2, manager.GetAll().Count);
    }

    [Fact]
    public void AddBooking_CaseInsensitiveRoomName_DetectsOverlap()
    {
        var manager = CreateManagerWithSampleBooking();

        var result = manager.AddBooking("Ola Hansen", "rom a", "2025-01-15", "09:00", "10:00", "Liten bokstav");

        Assert.StartsWith("Double booking:", result);
        Assert.Single(manager.GetAll());
    }

    [Fact]
    public void EditBooking_OwnTimeSlot_IsAllowed()
    {
        var manager = CreateManagerWithSampleBooking();

        var result = manager.EditBooking(1, "Kari Nordmann", "Rom A", "2025-01-15", "09:30", "10:30", "Flyttet");

        Assert.StartsWith("Booking updated", result);
        var updated = manager.GetById(1)!;
        Assert.Equal(new TimeOnly(9, 30), updated.Start);
        Assert.Equal(new TimeOnly(10, 30), updated.End);
    }

    [Fact]
    public void EditBooking_IntoAnotherBookingsSlot_IsRejectedAndKeepsOriginal()
    {
        var manager = CreateManagerWithSampleBooking();
        manager.AddBooking("Ola Hansen", "Rom A", "2025-01-15", "11:00", "12:00", "Lunsjmøte");

        var result = manager.EditBooking(1, "Kari Nordmann", "Rom A", "2025-01-15", "11:30", "12:30", "Konflikt");

        Assert.StartsWith("Double booking:", result);
        var original = manager.GetById(1)!;
        Assert.Equal(new TimeOnly(9, 0), original.Start);
        Assert.Equal(new TimeOnly(10, 0), original.End);
    }

    [Theory]
    [InlineData("10:00", "10:00")]
    [InlineData("11:00", "10:00")]
    public void AddBooking_EndNotAfterStart_IsRejected(string start, string end)
    {
        var manager = new BookingManager(useFile: false);

        var result = manager.AddBooking("Kari Nordmann", "Rom A", "2025-01-15", start, end, "Ugyldig tid");

        Assert.Equal("End time must be after start time.", result);
        Assert.Empty(manager.GetAll());
    }

    [Fact]
    public void AddBooking_InvalidRoom_IsRejected()
    {
        var manager = new BookingManager(useFile: false);

        var result = manager.AddBooking("Kari Nordmann", "Rom Z", "2025-01-15", "09:00", "10:00", "Ukjent rom");

        Assert.StartsWith("Invalid room.", result);
        Assert.Empty(manager.GetAll());
    }
}
