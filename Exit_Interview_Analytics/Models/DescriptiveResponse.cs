using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Exit_Interview_Analytics.Models
{
    public class DescriptiveResponse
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
        [StringLength(500)]
        public string AnswerText { get; set; } = string.Empty;

        public SurveyResponse? SurveyResponse { get; set; }
    }
}