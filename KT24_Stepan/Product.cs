public class Product : Entity
{
    public string Name { get; init; } = string.Empty;

    public override string ToString()
    {
        return $"Product #{Id}: {Name}";
    }
}
