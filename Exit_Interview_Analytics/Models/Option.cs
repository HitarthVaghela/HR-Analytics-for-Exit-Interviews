namespace Exit_Interview_Analytics.Models
{
	public class Option
	{
		public required int OptionId { get; set; }
		public int QuestionId { get; set; }
        public string? OptionText { get; set; }
        public bool IsOther { get; set; }
	}
}
