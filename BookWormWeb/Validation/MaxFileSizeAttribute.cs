using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace BookWormWeb.Validation;

[AttributeUsage(AttributeTargets.Property)]
public class MaxFileSizeAttribute : ValidationAttribute
{
    private readonly long _maxBytes;
    public MaxFileSizeAttribute(long bytes) => _maxBytes = bytes;

    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        if (value is not IFormFile file || file.Length == 0)
            return ValidationResult.Success;

        return file.Length > _maxBytes
            ? new ValidationResult(ErrorMessage)
            : ValidationResult.Success;
    }
}

[AttributeUsage(AttributeTargets.Property)]
public class AllowedExtensionsAttribute : ValidationAttribute
{
    private readonly string[] _extensions;
    public AllowedExtensionsAttribute(string[] extensions) => _extensions = extensions;

    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        if (value is not IFormFile file || file.Length == 0)
            return ValidationResult.Success;

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();

        return _extensions.Contains(ext)
            ? ValidationResult.Success
            : new ValidationResult(ErrorMessage);
    }
}
