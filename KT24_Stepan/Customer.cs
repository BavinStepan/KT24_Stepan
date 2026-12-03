public class Customer : Entity
{
    public string Email { get; init; } = string.Empty;

    public override string ToString()
    {
        return $"Customer #{Id}: {Email}";
    }
}
