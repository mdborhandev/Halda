using Halda.Core.DTO.DashBoard;
using Halda.Core.Enums;
using Halda.Core.Models;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class ApplicantApplicationRepository : BaseRepository2nd<ApplicantApplicationStatus, string>, IApplicantApplicationRepository
    {
        public ApplicantApplicationRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

       

        public async Task<int> GetOnProcessCountAsync(string companyId)
        {
            return await _dbContext.ApplicantApplicationStatus
            .Join(
                _dbContext.JobApplications,
                a => a.ApplicantId,
                j => j.ApplicantId,
                (a, j) => new { ApplicantApplicationStatus = a, JobApplication = j }
            )
            .Join(
                _dbContext.JobMileStones,
                aj => aj.JobApplication.JobPostId,
                jm => jm.JobPostId,
                (aj, jm) => new { aj.ApplicantApplicationStatus, aj.JobApplication, JobMilestone = jm }
            )
            .Where(joined => joined.JobMilestone.Status != 0 && joined.JobApplication.CompanyId == companyId) // Filter for jm.status <> 0
            .CountAsync();
        }

        public async Task<DashBoardDto> GetDashBoardData(string comid,CancellationToken token)
        {
            var shortList = await _dbContext.RecruitmentVariables.FirstOrDefaultAsync(x => x.Type == "Shortlist", token);
            var interview = await _dbContext.RecruitmentVariables.FirstOrDefaultAsync(x => x.Type == "Interview", token);
            var offerLetter = await _dbContext.RecruitmentVariables.FirstOrDefaultAsync(x => x.Type == "Offerletter", token);
            //Applied = _dbContext.JobApplications.Count(x => x.JobPostId == jobPost.Id),
            //            Rejected = _dbContext.ApplicantApplicationStatus.Count(x => x.JobPostId == jobPost.Id &&
            //                            x.RecruitmentVarId == shortList.Id && x.Status == Core.Enums.Status.Rejected),
            //            Shortlisted = _dbContext.ApplicantApplicationStatus.Count(x => x.JobPostId == jobPost.Id &&
            //                            x.RecruitmentVarId == shortList.Id && x.Status == Core.Enums.Status.Completed),
            //            Interview = _dbContext.ApplicantApplicationStatus.Count(x => x.JobPostId == jobPost.Id &&
            //                            x.RecruitmentVarId == interview.Id && x.Status == Core.Enums.Status.Completed)
            var dashBoardData = new DashBoardDto();
            dashBoardData.ApplicantDecline = await _dbContext.ApplicantApplicationStatus
                                            .Where(x => x.Status == Status.Rejected && x.JobPost.CompanyId == comid && x.JobPost.IsDelete != true )
                                            .CountAsync(token);
            dashBoardData.TotalApplicant = await _dbContext.JobApplications.Where(x => x.CompanyId == comid && x.JobPost.IsDelete != true).CountAsync(token);
            dashBoardData.Shortlisted =await _dbContext.ApplicantApplicationStatus.CountAsync(x => x.JobPost.CompanyId == comid && x.JobPost.IsDelete != true &&
                                        x.RecruitmentVarId == shortList.Id && x.Status == Core.Enums.Status.Completed,token);
            dashBoardData.RejectCandidiate = _dbContext.ApplicantApplicationStatus.Count(x => x.JobPost.CompanyId == comid && x.JobPost.IsDelete != true &&
                                       x.RecruitmentVarId == interview.Id && x.Status == Core.Enums.Status.Rejected);
            dashBoardData.Hiredcandidiate= _dbContext.ApplicantApplicationStatus.Count(x => x.JobPost.CompanyId == comid && x.JobPost.IsDelete != true &&
                                       x.RecruitmentVarId == offerLetter.Id && x.Status == Core.Enums.Status.Completed);
            dashBoardData.Interview = _dbContext.ApplicantApplicationStatus.Count(x => x.JobPost.CompanyId == comid && x.JobPost.IsDelete != true &&
                           x.RecruitmentVarId == interview.Id && x.Status == Core.Enums.Status.Completed);

            return dashBoardData;
        }
    }
}
