namespace DirectoryService.Domain;

public class DepartmentSlugValidationException : BadException
{
    public DepartmentSlugValidationException(string slug): base(DepartmentErrorr.DepartmentSlug.ValidationException(slug))
    {
        
    }
}