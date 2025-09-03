using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Exit_Interview_Analytics.Models
{
    public class SurveyResponse
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int EmployeeId { get; set; } // Foreign key to Employee.Id

        [Required]
        [StringLength(50)]
        [RegularExpression(@"^[A-Z]{2}\d{4}$", ErrorMessage = "Employee Code must be in format: 2 uppercase letters followed by 4 digits (e.g., AB1234)")]
        public string EmployeeCode { get; set; } = string.Empty; // For business logic, not a foreign key

        [Required]
        public DateTime SubmissionDate { get; set; }

        [ForeignKey("EmployeeId")]
        public Employee? Employee { get; set; }

        public List<DescriptiveResponse> DescriptiveResponses { get; set; } = new();
        public List<MultipleChoiceResponse> MultipleChoiceResponses { get; set; } = new();
        public List<RatingResponse> RatingResponses { get; set; } = new();
        public List<YesNoResponse> YesNoResponses { get; set; } = new();
    }
}