using CSharpFunctionalExtensions;
using Shared;

namespace DirectoryService.Domain;

public class Department
{
    public Guid Id { get; private set; }
    public DepartmentName Name { get; private set; } = default!;
    public DepartmentSlug Slug { get; private set; } = default!;
    public string Path { get; private set; } = default!;
    public Guid? ParentId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    private Department(DepartmentName name, DepartmentSlug slug, Guid? parentId, string path)
    {
        Name = name;
        Slug = slug;
        ParentId = parentId;
        Path = path;

        Id = Guid.CreateVersion7();
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    private Department(Guid id, DepartmentName name, DepartmentSlug slug, string path, Guid? parentId, DateTime createdAt, DateTime updatedAt)
    {
        Id = id;
        Name = name;
        Slug = slug;
        Path = path;
        ParentId = parentId;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    private Department() { }

    public static Result<Department, Errors> Create(DepartmentName? name, DepartmentSlug? slug, Guid? parentId, string? parentPath)
    {
        if (name is null)
            return Errorr.Validation(
                "department.name.is.empty",
                "Имя подразделения не может быть пустым",
                nameof(Name)).ToErrors();

        if (slug is null)
            return Errorr.Validation(
                "department.slug.is.empty",
                "Slug подразделения не может быть пустым",
                nameof(Slug)).ToErrors();

        if (parentId is not null && string.IsNullOrWhiteSpace(parentPath))
            return Errorr.Validation(
                "department.parent.path.is.empty",
                "Путь родительского подразделения не может быть пустым",
                nameof(ParentId)).ToErrors();

        string finalPath = parentId is null
            ? slug.Value
            : $"{parentPath}/{slug.Value}";

        return Result.Success<Department, Errors>(
            new Department(name, slug, parentId, finalPath));
    }

    public UnitResult<Errors> Update(DepartmentName? name, DepartmentSlug? slug)
    {
        if (name is null)
            return Errorr.Validation(
                "department.name.is.empty",
                "Имя подразделения не может быть пустым",
                nameof(Name)).ToErrors();

        if (slug is null)
            return Errorr.Validation(
                "department.slug.is.empty",
                "Slug подразделения не может быть пустым",
                nameof(Slug)).ToErrors();

        Name = name;
        Slug = slug;
        UpdatedAt = DateTime.UtcNow;

        return Result.Success<Errors>();
    }
}