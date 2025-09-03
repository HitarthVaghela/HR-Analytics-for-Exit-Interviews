using System;
using System.ComponentModel.DataAnnotations;

namespace Exit_Interview_Analytics.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Employee Code is required")]
        [RegularExpression(@"^[A-Z]{2}\d{4}$", ErrorMessage = "Employee Code must be in format: 2 uppercase letters followed by 4 digits (e.g., AB1234)")]
        [StringLength(50, ErrorMessage = "Employee Code cannot exceed 50 characters")]
        [Display(Name = "Employee Code")]
        public required string EmployeeCode { get; set; }

        [Required(ErrorMessage = "Employee Name is required")]
        [RegularExpression(@"^[A-Za-z\s]{2,}$", ErrorMessage = "Employee Name must contain only letters and spaces, minimum 2 characters")]
        [StringLength(100, ErrorMessage = "Employee Name cannot exceed 100 characters")]
        [Display(Name = "Employee Name")]
        public required string EmployeeName { get; set; }

        [Required(ErrorMessage = "Current Designation is required")]
        [StringLength(100, ErrorMessage = "Current Designation cannot exceed 100 characters")]
        [Display(Name = "Current Designation")]
        public required string CurrentDesignation { get; set; }

        [Required(ErrorMessage = "Department is required")]
        [StringLength(100, ErrorMessage = "Department cannot exceed 100 characters")]
        public required string Department { get; set; }

        [Required(ErrorMessage = "Institute is required")]
        [StringLength(100, ErrorMessage = "Institute cannot exceed 100 characters")]
        public required string Institute { get; set; }

        [Required(ErrorMessage = "Date of Joining is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Joining")]
        [DateNotInFuture(ErrorMessage = "Date of Joining cannot be in the future")]
        public required DateTime DateOfJoining { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Date of Resignation")]
        [DateGreaterThan("DateOfJoining", ErrorMessage = "Date of Resignation must be after Date of Joining")]
        [DateNotInFuture(ErrorMessage = "Date of Resignation cannot be in the future")]
        public DateTime? DateOfResignation { get; set; }

        [Required(ErrorMessage = "Reporting Authority is required")]
        [StringLength(100, ErrorMessage = "Reporting Authority cannot exceed 100 characters")]
        [RegularExpression(@"^[A-Za-z\s]{2,}$", ErrorMessage = "Reporting Authority must contain only letters and spaces, minimum 2 characters")]
        [Display(Name = "Reporting Authority")]
        public required string ReportingAuthority { get; set; }
    }

    public class DateNotInFutureAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value == null) return true;
            return (DateTime)value <= DateTime.Now.Date;
        }
    }

    public class DateGreaterThanAttribute : ValidationAttribute
    {
        private readonly string _comparisonProperty;

        public DateGreaterThanAttribute(string comparisonProperty)
        {
            _comparisonProperty = comparisonProperty;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null) return ValidationResult.Success;

            var currentValue = (DateTime)value;
            var property = validationContext.ObjectType.GetProperty(_comparisonProperty);

            if (property == null)
                throw new ArgumentException("Property with this name not found");

            var comparisonValue = (DateTime)property.GetValue(validationContext.ObjectInstance)!;

            return currentValue > comparisonValue
                ? ValidationResult.Success
                : new ValidationResult(ErrorMessage);
        }
    }
}