using Microsoft.AspNetCore.Http;

namespace Halda.Core.DTO.LearningAdmin
{
    public class AssessmentDto
    {
        public string? PassMark { get; set; }
        public string? CourseId { get; set; }
        public List<QuestionDto> Questions { get; set; } = new List<QuestionDto>();
    }

    public class QuizDto
    {
        public string PassMark { get; set; }
        public string ModuleId { get; set; }
        public string MaterialId { get; set; }
        public List<QuestionDto> Questions { get; set; } = new List<QuestionDto>();
    }

    public class QuestionDto
    {
        public string Type { get; set; } // MCQ, Checkbox, Short, Descriptive
        public string Text { get; set; }
        public string Marks { get; set; }
        public string? Answer { get; set; } // Only applicable for Short and Descriptive types
        public string File { get; set; } = "None";// Optional file attachment
        public IFormFile? Files { get; set; }
        public List<OptionDto>? Options { get; set; } = new List<OptionDto>(); // Only applicable for MCQ & Checkbox
    }

    public class OptionDto
    {
        public string OptionText { get; set; }
        public bool IsCorrect { get; set; }
        public string File { get; set; } = "None";  // Optional file for an option
        public IFormFile? Files { get; set; }
    }

}
