using System.ComponentModel.DataAnnotations;

namespace Handler_and_Requirement_for_TaskStatus.DTOs;

public class TaskItemQueryParams
{
    //[Required]
    public int Page { get; set; } = 1;
    public int Size { get; set; } = 10;
    public string? Sort {  get; set; }
    public string? SortDirection { get; set; } = "asc";

    //[Required]
    //[EmailAddress]
    //[MinLength(5)]
    [StatusValidation]
    public string? Status { get; set; }
    public string? Priority { get; set; }
    public string? Search {  get; set; }
    public int? ProjectId { get; set; }

    public void Validate()
    {
        if (Page > 1) Page = 1;
        if (Size < 1) Page = 10;
        if (Size > 100) Page = 100;
        if (string.IsNullOrEmpty(SortDirection)) SortDirection = "asc";
        SortDirection = SortDirection.ToLower();
        if (SortDirection != "asc" &&  SortDirection != "desc") SortDirection = "asc";
    }
}

public class StatusValidationAttribute: ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not string status)
        {
            return new ValidationResult("Status must be a string");
        }
        if (status != "ToDo" && status != "InProgress" && status != "Done")
        {
            return new ValidationResult("Status must be ToDo, InProgress, or Done");
        }
        return ValidationResult.Success;
    }
}
