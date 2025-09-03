using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Exit_Interview_Analytics.Models
{
    public class SurveyQuestion
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string QuestionKey { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string QuestionText { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string QuestionType { get; set; } = string.Empty; // e.g., "Descriptive", "MultipleChoice", "Rating", "YesNo"

        // Navigation property for related options
        public List<SurveyQuestionOption> Options { get; set; } = new();
    }
}