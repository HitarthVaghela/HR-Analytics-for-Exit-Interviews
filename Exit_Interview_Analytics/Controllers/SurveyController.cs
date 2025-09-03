using Exit_Interview_Analytics.Data;
using Exit_Interview_Analytics.Models;
using Exit_Interview_Analytics.Documents;
using Exit_Interview_Analytics.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Exit_Interview_Analytics.Controllers
{
    public class SurveyController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly ISurveyResponseRepository _surveyResponseRepository;
        private readonly ILogger<SurveyController> _logger;

        public SurveyController(
            ApplicationDbContext context,
            IEmployeeRepository employeeRepository,
            ISurveyResponseRepository surveyResponseRepository,
            ILogger<SurveyController> logger)
        {
            _context = context;
            _employeeRepository = employeeRepository;
            _surveyResponseRepository = surveyResponseRepository;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var questions = await _context.SurveyQuestions
                .Include(q => q.Options)
                .ToListAsync();
            var viewModel = new SurveyViewModel
            {
                Questions = questions,
                Options = await _context.SurveyQuestionOptions.ToListAsync(),
                SurveyResponse = new SurveyResponse { EmployeeCode = "" },
                DescriptiveResponses = questions
                    .Where(q => q.QuestionType == "Descriptive")
                    .Select(q => new DescriptiveResponse { QuestionKey = q.QuestionKey })
                    .ToList(),
                MultipleChoiceResponses = questions
                    .Where(q => q.QuestionType == "MultipleChoice")
                    .Select(q => new MultipleChoiceResponse { QuestionKey = q.QuestionKey, SelectedOption = "", ResponseValue = "" })
                    .ToList(),
                RatingResponses = questions
                    .Where(q => q.QuestionType == "Rating")
                    .Select(q => new RatingResponse { QuestionKey = q.QuestionKey })
                    .ToList(),
                YesNoResponses = questions
                    .Where(q => q.QuestionType == "YesNo")
                    .Select(q => new YesNoResponse { QuestionKey = q.QuestionKey })
                    .ToList()
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SurveyViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                viewModel.Questions = await _context.SurveyQuestions
                    .Include(q => q.Options)
                    .ToListAsync();
                viewModel.Options = await _context.SurveyQuestionOptions.ToListAsync();
                return View(viewModel);
            }

            // Validate EmployeeCode and get EmployeeId
            var employee = await _employeeRepository.GetByEmployeeCodeAsync(viewModel.SurveyResponse.EmployeeCode);
            if (employee == null)
            {
                ModelState.AddModelError("SurveyResponse.EmployeeCode", "Invalid Employee Code.");
                viewModel.Questions = await _context.SurveyQuestions
                    .Include(q => q.Options)
                    .ToListAsync();
                viewModel.Options = await _context.SurveyQuestionOptions.ToListAsync();
                return View(viewModel);
            }

            viewModel.SurveyResponse.EmployeeId = employee.Id;
            viewModel.SurveyResponse.SubmissionDate = DateTime.UtcNow;

            // Save SurveyResponse first to get its Id
            await _surveyResponseRepository.AddSurveyResponseAsync(viewModel.SurveyResponse);
            var responseId = viewModel.SurveyResponse.Id;

            // Assign SurveyResponseId to related responses
            foreach (var response in viewModel.DescriptiveResponses)
            {
                if (!string.IsNullOrWhiteSpace(response.AnswerText))
                {
                    response.SurveyResponseId = responseId;
                    viewModel.SurveyResponse.DescriptiveResponses.Add(response);
                }
            }

            foreach (var response in viewModel.MultipleChoiceResponses)
            {
                if (!string.IsNullOrWhiteSpace(response.SelectedOption) || (response.IsOther && !string.IsNullOrWhiteSpace(response.OtherText)))
                {
                    response.SurveyResponseId = responseId;
                    if (response.IsOther && !string.IsNullOrWhiteSpace(response.OtherText))
                    {
                        response.SelectedOption = response.OtherText;
                    }
                    response.ResponseValue = response.SelectedOption;
                    viewModel.SurveyResponse.MultipleChoiceResponses.Add(response);
                }
            }

            foreach (var response in viewModel.RatingResponses)
            {
                if (response.Rating > 0)
                {
                    response.SurveyResponseId = responseId;
                    viewModel.SurveyResponse.RatingResponses.Add(response);
                }
            }

            foreach (var response in viewModel.YesNoResponses)
            {
                if (!string.IsNullOrWhiteSpace(response.Answer))
                {
                    response.SurveyResponseId = responseId;
                    viewModel.SurveyResponse.YesNoResponses.Add(response);
                }
            }

            // Update SurveyResponse with related responses
            await _surveyResponseRepository.UpdateSurveyResponseAsync(viewModel.SurveyResponse);

            return RedirectToAction("ThankYou");
        }

        public IActionResult ThankYou()
        {
            return View();
        }

        public IActionResult Download()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> DownloadPdf(string employeeCode)
        {
            if (string.IsNullOrWhiteSpace(employeeCode) || !Regex.IsMatch(employeeCode, @"^[A-Z]{2}\d{4}$"))
            {
                TempData["Error"] = "Invalid Employee Code. It must be 2 uppercase letters followed by 4 digits (e.g., AB1234).";
                return RedirectToAction("Download");
            }

            var employee = await _employeeRepository.GetByEmployeeCodeAsync(employeeCode.ToUpper());
            if (employee == null)
            {
                TempData["Error"] = "Employee not found.";
                return RedirectToAction("Download");
            }

            var surveyResponse = await _surveyResponseRepository.GetByEmployeeCodeAsync(employeeCode.ToUpper());
            if (surveyResponse == null)
            {
                TempData["Error"] = "No survey response found.";
                return RedirectToAction("Download");
            }

            // Fetch all questions to create a mapping of QuestionType:QuestionKey to QuestionText
            var questions = await _context.SurveyQuestions
                .AsNoTracking()
                .ToListAsync();
            var questionTextMap = questions.ToDictionary(
                q => $"{q.QuestionType}:{q.QuestionKey}",
                q => q.QuestionText
            );

            try
            {
                var report = new ExitInterviewReport(employee, surveyResponse, questionTextMap);
                var pdfBytes = report.GeneratePdf();
                return File(pdfBytes, "application/pdf", $"Exit_Interview_{employeeCode}.pdf");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating PDF for EmployeeCode: {EmployeeCode}", employeeCode);
                TempData["Error"] = "An error occurred while generating the PDF. Please try again.";
                return RedirectToAction("Download");
            }
        }
    }
}