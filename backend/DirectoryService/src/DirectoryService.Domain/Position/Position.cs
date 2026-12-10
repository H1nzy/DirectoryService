using CSharpFunctionalExtensions;
using Shared;

namespace DirectoryService.Domain;

public class Position
{
    public Guid Id { get; }
    public PositionName Name { get; private set; } = default!;
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    private Position(PositionName name)
    {
        Name = name;

        Id = Guid.CreateVersion7();
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    private Position() { }

    public static Result<Position, Errors> Create(PositionName? name)
    {
        if (name is null)
            return Errorr.Validation(
                "position.name.is.empty",
                "Имя должности не может быть пустым",
                nameof(Name)).ToErrors();

        return Result.Success<Position, Errors>(new Position(name));
    }
}