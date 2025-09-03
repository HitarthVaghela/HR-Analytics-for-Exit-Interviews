using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Exit_Interview_Analytics.Models
{
    public class YesNoResponse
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
        [StringLength(10)]
        public string Answer { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Justification { get; set; }

        public SurveyResponse? SurveyResponse { get; set; }
    }
}