using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Exit_Interview_Analytics.Models
{
    public class MultipleChoiceResponse
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey("SurveyResponse")]
        public int SurveyResponseId { get; set; }

        [Required]
        [StringLength(50)]
        public string QuestionKey { get; set; } = string.Empty;

        [Required]
        public int QuestionId { get; set; }

        [Required]
        [StringLength(100)]
        public string SelectedOption { get; set; } = string.Empty;

        [StringLength(100)]
        public string ResponseValue { get; set; } = string.Empty;

        public bool IsOther { get; set; }

        [StringLength(100)]
        public string? OtherText { get; set; }

        public SurveyResponse? SurveyResponse { get; set; }
    }
}