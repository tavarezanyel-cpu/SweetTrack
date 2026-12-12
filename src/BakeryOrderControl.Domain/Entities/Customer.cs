namespace BakeryOrderControl.Domain.Entities;

public class Customer : Person
{
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public List<Order> Orders { get; set; } = new();

    public Customer() { }

    public Customer(string name, string phone) : base(name, phone) { }

    public Customer(string name, string phone, string email, string address) : base(name, phone)
    {
        Email = email;
        Address = address;
    }

    public override string GetSummary() => $"{Name} ({Phone})";
}
