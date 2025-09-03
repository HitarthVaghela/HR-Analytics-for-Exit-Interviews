using Exit_Interview_Analytics.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Exit_Interview_Analytics.Documents
{
    public class ExitInterviewReport
    {
        private readonly Employee _employee;
        private readonly SurveyResponse _surveyResponse;
        private readonly Dictionary<string, string> _questionTextMap; // Maps QuestionType:QuestionKey to QuestionText

        public ExitInterviewReport(Employee employee, SurveyResponse surveyResponse, Dictionary<string, string> questionTextMap)
        {
            _employee = employee;
            _surveyResponse = surveyResponse;
            _questionTextMap = questionTextMap;
        }

        public byte[] GeneratePdf()
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(1, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    page.Header()
                        .Text("Exit Interview Report")
                        .SemiBold().FontSize(20).FontColor(Colors.Blue.Medium);

                    page.Content()
                        .PaddingVertical(1, Unit.Centimetre)
                        .Column(column =>
                        {
                            // Employee Details
                            column.Item().Text($"Employee Code: {_employee.EmployeeCode}");
                            column.Item().Text($"Employee Name: {_employee.EmployeeName}");
                            column.Item().Text($"Submission Date: {_surveyResponse.SubmissionDate:yyyy-MM-dd}");
                            column.Item().PaddingVertical(10);

                            // Descriptive Responses
                            if (_surveyResponse.DescriptiveResponses.Any())
                            {
                                column.Item().Text("Descriptive Responses").FontSize(16).SemiBold();
                                foreach (var response in _surveyResponse.DescriptiveResponses)
                                {
                                    var key = $"Descriptive:{response.QuestionKey}";
                                    var questionText = _questionTextMap.ContainsKey(key)
                                        ? _questionTextMap[key]
                                        : response.QuestionKey;
                                    column.Item().Text($"Q: {questionText}").Italic();
                                    column.Item().Text($"A: {response.AnswerText}");
                                    column.Item().PaddingVertical(5);
                                }
                            }

                            // Multiple Choice Responses
                            if (_surveyResponse.MultipleChoiceResponses.Any())
                            {
                                column.Item().Text("Multiple Choice Responses").FontSize(16).SemiBold();
                                foreach (var response in _surveyResponse.MultipleChoiceResponses)
                                {
                                    var key = $"MultipleChoice:{response.QuestionKey}";
                                    var questionText = _questionTextMap.ContainsKey(key)
                                        ? _questionTextMap[key]
                                        : response.QuestionKey;
                                    column.Item().Text($"Q: {questionText}").Italic();
                                    column.Item().Text($"A: {response.SelectedOption}");
                                    if (response.IsOther && !string.IsNullOrEmpty(response.OtherText))
                                        column.Item().Text($"Other: {response.OtherText}");
                                    column.Item().PaddingVertical(5);
                                }
                            }

                            // Rating Responses
                            if (_surveyResponse.RatingResponses.Any())
                            {
                                column.Item().Text("Rating Responses").FontSize(16).SemiBold();
                                foreach (var response in _surveyResponse.RatingResponses)
                                {
                                    var key = $"Rating:{response.QuestionKey}";
                                    var questionText = _questionTextMap.ContainsKey(key)
                                        ? _questionTextMap[key]
                                        : response.QuestionKey;
                                    column.Item().Text($"Q: {questionText}").Italic();
                                    column.Item().Text($"A: {response.Rating}");
                                    column.Item().PaddingVertical(5);
                                }
                            }

                            // Yes/No Responses
                            if (_surveyResponse.YesNoResponses.Any())
                            {
                                column.Item().Text("Yes/No Responses").FontSize(16).SemiBold();
                                foreach (var response in _surveyResponse.YesNoResponses)
                                {
                                    var key = $"YesNo:{response.QuestionKey}";
                                    var questionText = _questionTextMap.ContainsKey(key)
                                        ? _questionTextMap[key]
                                        : response.QuestionKey;
                                    column.Item().Text($"Q: {questionText}").Italic();
                                    column.Item().Text($"A: {response.Answer}");
                                    if (!string.IsNullOrEmpty(response.Justification))
                                        column.Item().Text($"Justification: {response.Justification}");
                                    column.Item().PaddingVertical(5);
                                }
                            }
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text(x =>
                        {
                            x.Span("Page ");
                            x.CurrentPageNumber();
                        });
                });
            }).GeneratePdf();
        }
    }
}