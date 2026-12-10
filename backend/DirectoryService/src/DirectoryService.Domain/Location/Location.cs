using CSharpFunctionalExtensions;
using Shared;

namespace DirectoryService.Domain;

public class Location
{
    public Guid Id { get; private set; }
    public LocationName Name { get; private set; } = default!;
    public Address Address { get; private set; } = default!;

    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    private Location(LocationName name, Address address)
    {
        Name = name;
        Address = address;

        Id = Guid.CreateVersion7();
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    private Location(Guid id, LocationName name, Address address, DateTime createdAt, DateTime updatedAt)
    {
        Id = id;
        Name = name;
        Address = address;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    private Location() { }

    public static Result<Location, Errors> Create(LocationName? name, Address? address)
    {
        if (name is null)
            return Errorr.Validation(
                "location.name.is.empty",
                "Имя локации не может быть пустым",
                nameof(Name)).ToErrors();

        if (address is null)
            return Errorr.Validation(
                "address.is.empty",
                "Адрес локации не может быть пустым",
                nameof(Address)).ToErrors();

        return Result.Success<Location, Errors>(new Location(name, address));
    }

    public UnitResult<Errors> Update(LocationName? name, Address? address)
    {
        if (name is null)
            return Errorr.Validation(
                "location.name.is.empty",
                "Имя локации не может быть пустым",
                nameof(Name)).ToErrors();

        if (address is null)
            return Errorr.Validation(
                "address.is.empty",
                "Адрес локации не может быть пустым",
                nameof(Address)).ToErrors();

        Name = name;
        Address = address;
        UpdatedAt = DateTime.UtcNow;

        return UnitResult.Success<Errors>();
    }
}