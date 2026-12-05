public class Comment
{
    private string _name;
    private string _message;

    public Comment(string name, string message)
    {
        _name = name;
        _message = message;
    }

    public void Display()
    {
        Console.WriteLine($"{_name}: {_message}");
    }
}