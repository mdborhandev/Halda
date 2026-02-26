using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.LearningAdmin
{
    public class CourseDto
    {
        public string SelectedDesignation { get; set; }
        public string CourseTitle { get; set; }
        public string courseId { get; set; }
        public string CourseDescription { get; set; }
        public DurationDto Duration { get; set; } = new DurationDto();
        public List<string> Instructors { get; set; } = new List<string>();
        public string About { get; set; }
        public string CourseContent { get; set; }
        //public string AdditionalCourse { get; set; }
        public string AssessmentText { get; set; }
        public List<string> Assessments { get; set; } = new List<string>();
        public string File { get; set; }  // Image file upload
    }

    public class DurationDto
    {
        public float Value { get; set; }
        public string Unit { get; set; } = "Minutes";
    }
}
