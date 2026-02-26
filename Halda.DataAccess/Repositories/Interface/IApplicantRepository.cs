using Halda.Core.DTO;
using Halda.Core.DTO.PreOnboarding;
using Halda.Core.Models;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IApplicantRepository : IRepository2nd<Applicant, string>
    {
        Task<Assignment> GetFilePath(string id, CancellationToken token);
        Task<ApplicantAssignment> GetSubmittedFilePath(string applicantId, string jobPostId, string assignmentId, int? serial, CancellationToken token);
        Task<JobApplication> GetJobApplication(string applicantId, string jobPostId, CancellationToken token);
        Task<JobApplication> GetJobApplicationById(string id, CancellationToken token);
        bool CreateApplicant(ApplicantDTO applicant);

        Task<string> CreateApplicantAsync(JobApplicationDTO jobApplicationDto, CancellationToken token);
        Task<string> UpdateMilestoneStatus(MilestoneStatusDTO milestoneStatusDTO, CancellationToken token);

        Task<string> SaveAssignment(AssignmentDTO assignmentDto, string filesJson, CancellationToken token);

        Task<IList<AssignmentDto>> GetAssignment(
       string comId,
       string designationId,
       CancellationToken token);
        Task<bool> AssignAssignment(ApplicantAssignmentDTO applicantAssignmentDTO);

        Task<(List<AssignmentApplicantsDTO> Applicants, int TotalCount)> GetAssignmentApplicants(
             string jobPostId,
             string milestoneId,
             string comId,
             int pageNumber,
             int pageSize,
             CancellationToken token);
        Task AssignmentApprove(List<string> assignmentIds, string applicantId, int serial, bool status, CancellationToken token);
        Task<List<JobDashboardDTO>> GetApplicantJobApplicationsAsync(string applicantId);

        Task<JobDetailsViewModel> GetJobDetailsById(string jobPostId, string applicantId, CancellationToken token);
        //Done By fida
        Task<JobDetailsViewModel> GetJobApplicantsById(string jobPostId, string applicantId, CancellationToken token);


        Task<List<SubmissionDTO>> GetSubmissionList(string assignmentId, string comId, CancellationToken token);

        Task<string> OfferLetter(OfferLetterDTO offerLetterDTO, CancellationToken token);
        Task<string> RejectReason(OfferLetterDTO offerLetterDTO, CancellationToken token);

        Task<PaginatedResult<OfferLetterApplicantsDTO>> GetOfferLetterApplicants(
                    OfferLetterApplicantsDTO offerLetterApplicantsDTO, CancellationToken token);
        Task<string> InterviewSurvey(InterviewSurveyDTO interviewSurveyDTO, CancellationToken token);

        Task<List<JobApplicationViewModel>> GetUsersByJobPost(string jobPostId, string comId, CancellationToken token);
        Task<JobApplication> GetApplicationInfo(string applicantId, CancellationToken token);
        Task<bool> UpdateAssignmentStartedStatusAsync(string assignmentId, string applicantId, bool isStarted, CancellationToken token);
        Task UpdateAssessmentApplicant(OfferLetterDTO dTO, CancellationToken token);

        Task<List<JobApplicationViewModel>> GetSourcesData(string comId, string jobPostId, CancellationToken token);
    }
}
