using Exit_Interview_Analytics.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Exit_Interview_Analytics.Repositories
{
    public interface ISurveyResponseRepository
    {
        Task<SurveyResponse?> GetSurveyResponseByIdAsync(int id);
        Task<SurveyResponse?> GetByEmployeeCodeAsync(string employeeCode);
        Task<List<SurveyResponse>> GetAllSurveyResponsesAsync();
        Task AddSurveyResponseAsync(SurveyResponse surveyResponse);
        Task UpdateSurveyResponseAsync(SurveyResponse surveyResponse);
        Task DeleteSurveyResponseAsync(int id);
    }
}