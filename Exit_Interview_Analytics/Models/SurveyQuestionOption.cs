using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Exit_Interview_Analytics.Models
{
    public class SurveyQuestionOption
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey("SurveyQuestion")]
        public int SurveyQuestionId { get; set; }

        [Required]
        [StringLength(100)]
        public string OptionValue { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string OptionText { get; set; } = string.Empty;

        public bool IsOther { get; set; }

        public SurveyQuestion? SurveyQuestion { get; set; }
    }
}