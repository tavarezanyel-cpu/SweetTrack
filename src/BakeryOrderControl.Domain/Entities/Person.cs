namespace BakeryOrderControl.Domain.Entities;

/// <summary>Abstract base class for any person in the system.</summary>
public abstract class Person
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;

    protected Person() { }                       // required by EF Core

    protected Person(string name, string phone)
    {
        Name = name;
        Phone = phone;
    }

    /// <summary>Each derived class decides how it describes itself.</summary>
    public abstract string GetSummary();
}
