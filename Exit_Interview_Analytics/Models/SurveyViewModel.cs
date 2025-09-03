using System.Collections.Generic;

namespace Exit_Interview_Analytics.Models
{
    public class SurveyViewModel
    {
        public List<SurveyQuestion> Questions { get; set; } = new();
        public List<SurveyQuestionOption> Options { get; set; } = new();
        public SurveyResponse SurveyResponse { get; set; } = new() { EmployeeCode = "" };
        public List<DescriptiveResponse> DescriptiveResponses { get; set; } = new();
        public List<MultipleChoiceResponse> MultipleChoiceResponses { get; set; } = new();
        public List<RatingResponse> RatingResponses { get; set; } = new();
        public List<YesNoResponse> YesNoResponses { get; set; } = new();
    }
}