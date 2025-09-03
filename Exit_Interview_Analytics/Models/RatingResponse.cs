using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Exit_Interview_Analytics.Models
{
    public class RatingResponse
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
        [Range(1, 10)]
        public int Rating { get; set; }

        public SurveyResponse? SurveyResponse { get; set; }
    }
}