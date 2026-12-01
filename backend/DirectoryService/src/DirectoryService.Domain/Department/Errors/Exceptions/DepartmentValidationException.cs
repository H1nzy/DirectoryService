namespace DirectoryService.Domain;
using Shared;
 public class DepartmentValidationException : BadException
{
    public DepartmentValidationException(): base(DepartmentErrorr.Department.ValidationException())
    {
        
    }
}

public class SlugValidationException : BadException
{
    public SlugValidationException(): base(DepartmentErrorr.Slug.ValidationException())
    {
        
    }
}

public class DepartmentParentValidationException : BadException
{
    public DepartmentParentValidationException(Guid id): base(DepartmentErrorr.DepartmentParent.ValidationException(id))
    {
        
    }
}