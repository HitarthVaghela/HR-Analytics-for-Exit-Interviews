using Exit_Interview_Analytics.Data;
using Exit_Interview_Analytics.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Exit_Interview_Analytics.Repositories
{
    public class SurveyResponseRepository : ISurveyResponseRepository
    {
        private readonly ApplicationDbContext _context;

        public SurveyResponseRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<SurveyResponse?> GetSurveyResponseByIdAsync(int id)
        {
            return await _context.SurveyResponses
                .Include(s => s.DescriptiveResponses)
                .Include(s => s.MultipleChoiceResponses)
                .Include(s => s.RatingResponses)
                .Include(s => s.YesNoResponses)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<SurveyResponse?> GetByEmployeeCodeAsync(string employeeCode)
        {
            return await _context.SurveyResponses
                .Include(s => s.DescriptiveResponses)
                .Include(s => s.MultipleChoiceResponses)
                .Include(s => s.RatingResponses)
                .Include(s => s.YesNoResponses)
                .FirstOrDefaultAsync(s => s.EmployeeCode == employeeCode);
        }

        public async Task<List<SurveyResponse>> GetAllSurveyResponsesAsync()
        {
            return await _context.SurveyResponses
                .Include(s => s.DescriptiveResponses)
                .Include(s => s.MultipleChoiceResponses)
                .Include(s => s.RatingResponses)
                .Include(s => s.YesNoResponses)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task AddSurveyResponseAsync(SurveyResponse surveyResponse)
        {
            _context.SurveyResponses.Add(surveyResponse);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateSurveyResponseAsync(SurveyResponse surveyResponse)
        {
            _context.SurveyResponses.Update(surveyResponse);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteSurveyResponseAsync(int id)
        {
            var surveyResponse = await GetSurveyResponseByIdAsync(id);
            if (surveyResponse != null)
            {
                _context.SurveyResponses.Remove(surveyResponse);
                await _context.SaveChangesAsync();
            }
        }
    }
}