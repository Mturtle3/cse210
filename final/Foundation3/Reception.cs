public class Reception : Event
{
    private string _email;

    public Reception(string title, string description, string date, string time, Address address, string email) : base(title, description, date, time, address)
    {
        _email = email;
    }

    public override string GetFullDetails()
    {
        return GetStandardDetails() + "\n" +
               $"Event Type: {GetEventType()}\n" +
               $"RSVP Email: {_email}";
    }

    public override string GetEventType()
    {
        return "Reception";
    }
}
