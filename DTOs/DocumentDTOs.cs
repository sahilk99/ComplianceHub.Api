using System;
using System.ComponentModel.DataAnnotations;

namespace Compliance_Hub.api.DTOs
{
    public class FutureDateAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is DateTime date)
            {
                if (date.Date > DateTime.UtcNow.Date)
                {
                    return ValidationResult.Success;
                }
                return new ValidationResult(ErrorMessage ?? "Date must be in the future.");
            }
            return ValidationResult.Success;
        }
    }

    public class CreateDocumentDTO
    {
        [Required]
        [MaxLength(200)]
        public required string Title { get; set; }
        
        [Required]
        [RegularExpression("^(Policy|Procedure|Guideline|Record)$", ErrorMessage = "Category must be one of: Policy, Procedure, Guideline, Record")]
        public string? Category { get; set; }
        
        public string? FileUrl { get; set; }
        public int? DepartmentId { get; set; }
        
        [Required]
        [FutureDate(ErrorMessage = "ExpiryDate must be a future date.")]
        public DateTime? ExpiryDate { get; set; }
    }

    public class UpdateDocumentDTO
    {
        public string? Title { get; set; }
        public string? Category { get; set; }
        public string? FileUrl { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string? Status { get; set; }
    }

    public class DocumentResponseDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Category { get; set; }
        public string? FileUrl { get; set; }
        public int UploadedById { get; set; }
        public string? UploadedByName { get; set; }
        public int? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
