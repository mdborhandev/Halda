using Halda.Core.DTO.Performance;
using Halda.Core.Enums;
using Halda.Core.Models.Performance;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class PerformanceDashboardRepository : BaseRepository<AppraisalCycle, string>, IPerformanceDashboardRepository
    {
        public PerformanceDashboardRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }


        public async Task<ChartDataResponse> GetAppraisalStatusDistribution(string appraisalCycleId, string companyId, CancellationToken token)
        {
            var data = await _dbContext.appraisalCycleEmployees
                .Where(x => x.AppraisalCycleId == appraisalCycleId && !x.IsDelete)
                .GroupBy(x => x.Status)
                .Select(g => new
                {
                    Status = g.Key.HasValue ? g.Key.Value.ToString() : "Not Started",
                    Count = g.Count()
                })
                .ToListAsync(token);

            return new ChartDataResponse
            {
                Label = data.Select(x => x.Status).ToList(),
                Sets = new List<DataSet>
        {
            new DataSet
            {
                Label = "Employee Count",
                Data = data.Select(x => (double)x.Count).ToList()
            }
        }
            };
        }

        public async Task<ChartDataResponse> GetModuleWiseScoreDistribution(string appraisalCycleId, string companyId, string employeeId, CancellationToken token)
        {
            // Get data from AppraisalEmployeeModuleScore table which has ModuleName
            var data = await _dbContext.appraisalEmployeeModuleScores
                .Where(x => x.AppraisalCycleId == appraisalCycleId && x.EmpId == employeeId && !x.IsDelete)
                .Select(x => new
                {
                    Module = x.ModuleName.ToString(),
                    Score = x.AverageScore ?? 0,
                    Weightage = x.TotalWeightage ?? 0
                })
                .ToListAsync(token);

            return new ChartDataResponse
            {
                Label = data.Select(x => x.Module).ToList(),
                Sets = new List<DataSet>
        {
            new DataSet
            {
                Label = "Average Score",
                Data = data.Select(x => x.Score).ToList()
            },
            new DataSet
            {
                Label = "Weightage",
                Data = data.Select(x => (double)x.Weightage).ToList()
            }
        }
            };
        }

        public async Task<ChartDataResponse> GetEmployeePerformanceComparison(string appraisalCycleId, string companyId, List<string> employeeIds, CancellationToken token)
        {
            var data = await _dbContext.appraisalEmployeeScores
                .Where(x => x.AppraisalCycleId == appraisalCycleId && employeeIds.Contains(x.EmpId) && !x.IsDelete)
                .Join(_dbContext.Employees,
                    score => score.EmpId,
                    emp => emp.Id,
                    (score, emp) => new
                    {
                        EmployeeName = emp.FirstName + " " + emp.LastName,
                        Score = score.OverallAverageScore ?? 0
                    })
                .ToListAsync(token);

            return new ChartDataResponse
            {
                Label = data.Select(x => x.EmployeeName).ToList(),
                Sets = new List<DataSet>
        {
            new DataSet
            {
                Label = "Overall Score",
                Data = data.Select(x => x.Score).ToList()
            }
        }
            };
        }

        public async Task<ChartDataResponse> GetReviewerWiseScores(string appraisalCycleId, string employeeId, string companyId, CancellationToken token)
        {
            var data = await _dbContext.appraisalReviewerScores
                .Where(x => x.AppraisalCycleId == appraisalCycleId && x.EmpId == employeeId && !x.IsDelete)
                .Join(_dbContext.Employees,
                    score => score.ReviewerEmpId,
                    emp => emp.Id,
                    (score, emp) => new
                    {
                        ReviewerName = emp.FirstName + " " + emp.LastName,
                        Score = score.OverallAverageScore ?? 0
                    })
                .ToListAsync(token);

            return new ChartDataResponse
            {
                Label = data.Select(x => x.ReviewerName).ToList(),
                Sets = new List<DataSet>
        {
            new DataSet
            {
                Label = "Reviewer Score",
                Data = data.Select(x => x.Score).ToList()
            }
        }
            };
        }

        public async Task<ChartDataResponse> GetPerformanceBoxDistribution(string appraisalCycleId, string companyId, CancellationToken token)
        {
            var boxSetup = await _dbContext.performanceBoxSetups
                .Where(x => x.AppraisalCycleId == appraisalCycleId && !x.IsDelete)
                .Include(x => x.Boxes)
                .FirstOrDefaultAsync(token);

            if (boxSetup == null || boxSetup.Boxes == null || !boxSetup.Boxes.Any())
                return new ChartDataResponse { Label = new List<string>(), Sets = new List<DataSet>() };

            var employeeScores = await _dbContext.appraisalEmployeeScores
                .Where(x => x.AppraisalCycleId == appraisalCycleId && !x.IsDelete)
                .Select(x => x.OverallAverageScore ?? 0)
                .ToListAsync(token);

            var boxDistribution = boxSetup.Boxes
                .OrderBy(x => x.StartValue)
                .Select(box => new
                {
                    BoxName = box.BoxName ?? "Unnamed",
                    Count = employeeScores.Count(score =>
                        score >= (box.StartValue ?? 0) && score <= (box.EndValue ?? 100))
                })
                .ToList();

            return new ChartDataResponse
            {
                Label = boxDistribution.Select(x => x.BoxName).ToList(),
                Sets = new List<DataSet>
        {
            new DataSet
            {
                Label = "Employee Count",
                Data = boxDistribution.Select(x => (double)x.Count).ToList()
            }
        }
            };
        }

        public async Task<ChartDataResponse> GetAttendanceMetrics(string appraisalCycleId, string companyId, List<string> employeeIds, CancellationToken token)
        {
            var data = await _dbContext.attendanceRecords
                .Where(x => x.AppraisalCycleId == appraisalCycleId && employeeIds.Contains(x.EmpID) && !x.IsDelete)
                .Join(_dbContext.Employees,
                    att => att.EmpID,
                    emp => emp.Id,
                    (att, emp) => new
                    {
                        EmployeeName = emp.FirstName + " " + emp.LastName,
                        PresentDays = att.PresentDays ?? 0,
                        AbsentDays = att.AbsentDays ?? 0,
                        LateDays = att.LateDays ?? 0
                    })
                .ToListAsync(token);

            return new ChartDataResponse
            {
                Label = data.Select(x => x.EmployeeName).ToList(),
                Sets = new List<DataSet>
        {
            new DataSet
            {
                Label = "Present Days",
                Data = data.Select(x => (double)x.PresentDays).ToList()
            },
            new DataSet
            {
                Label = "Absent Days",
                Data = data.Select(x => (double)x.AbsentDays).ToList()
            },
            new DataSet
            {
                Label = "Late Days",
                Data = data.Select(x => (double)x.LateDays).ToList()
            }
        }
            };
        }

        public async Task<ChartDataResponse> GetKPIAchievementRate(string appraisalCycleId, string companyId, string employeeId, CancellationToken token)
        {
            var data = await _dbContext.kPIEmployees
                .Where(x => x.AppraisalCycleId == appraisalCycleId && x.EmpId == employeeId && !x.IsDelete)
                .Join(_dbContext.kPIMasters,
                    kpi => kpi.KPIId,
                    master => master.Id,
                    (kpi, master) => new
                    {
                        KPIName = master.Name ?? "Unnamed KPI",
                        Achievement = kpi.AchievementPercentage ?? 0
                    })
                .ToListAsync(token);

            return new ChartDataResponse
            {
                Label = data.Select(x => x.KPIName).ToList(),
                Sets = new List<DataSet>
        {
            new DataSet
            {
                Label = "Achievement %",
                Data = data.Select(x => (double)x.Achievement).ToList()
            }
        }
            };
        }

        public async Task<ChartDataResponse> GetSkillPerformanceRadar(string appraisalCycleId, string employeeId, string companyId, CancellationToken token)
        {
            var data = await _dbContext.EmpSkillPerformances
                .Where(x => x.AppraisalCycleId == appraisalCycleId && x.EmpId == employeeId && !x.IsDelete)
                .Join(_dbContext.SkillMasters,
                    skill => skill.SkillID,
                    master => master.Id,
                    (skill, master) => new
                    {
                        SkillName = master.Name ?? "Unnamed Skill",
                        Score = skill.Empscore ?? 0
                    })
                .ToListAsync(token);

            return new ChartDataResponse
            {
                Label = data.Select(x => x.SkillName).ToList(),
                Sets = new List<DataSet>
        {
            new DataSet
            {
                Label = "Skill Score",
                Data = data.Select(x => (double)x.Score).ToList()
            }
        }
            };
        }

        public async Task<List<DashboardSummaryCard>> GetDashboardSummaryCards(string appraisalCycleId, string companyId, CancellationToken token)
        {
            var totalEmployees = await _dbContext.appraisalCycleEmployees
                .CountAsync(x => x.AppraisalCycleId == appraisalCycleId && !x.IsDelete, token);

            var completedReviews = await _dbContext.appraisalCycleEmployees
                .CountAsync(x => x.AppraisalCycleId == appraisalCycleId &&
                    x.Status == AppraisalStatus.Completed && !x.IsDelete, token);

            var avgScoreResult = await _dbContext.appraisalEmployeeScores
                .Where(x => x.AppraisalCycleId == appraisalCycleId && !x.IsDelete)
                .Select(x => x.OverallAverageScore ?? 0)
                .ToListAsync(token);

            var avgScore = avgScoreResult.Any() ? avgScoreResult.Average() : 0;

            var pendingReviews = totalEmployees - completedReviews;

            // Get self-review completion
            var selfReviewCompleted = await _dbContext.appraisalCycleEmployees
                .CountAsync(x => x.AppraisalCycleId == appraisalCycleId &&
                    x.SelfReviewStatus == AppraisalStatus.Completed && !x.IsDelete, token);

            return new List<DashboardSummaryCard>
    {
        new DashboardSummaryCard
        {
            Title = "Total Employees",
            Value = totalEmployees.ToString(),
            Icon = "bi-people-fill",
            Color = "primary"
        },
        new DashboardSummaryCard
        {
            Title = "Completed Reviews",
            Value = completedReviews.ToString(),
            Icon = "bi-check-circle-fill",
            Color = "success"
        },
        new DashboardSummaryCard
        {
            Title = "Pending Reviews",
            Value = pendingReviews.ToString(),
            Icon = "bi-clock-fill",
            Color = "warning"
        },
        new DashboardSummaryCard
        {
            Title = "Average Score",
            Value = avgScore.ToString("F2"),
            Icon = "bi-star-fill",
            Color = "info"
        },
        new DashboardSummaryCard
        {
            Title = "Self Reviews Done",
            Value = selfReviewCompleted.ToString(),
            Icon = "bi-person-check-fill",
            Color = "secondary"
        }
    };
        }

        // Additional useful methods for the dashboard

        public async Task<ChartDataResponse> GetKRAPerformance(string appraisalCycleId, string companyId, string employeeId, CancellationToken token)
        {
            var data = await _dbContext.kRAEmps
                .Where(x => x.AppraisalCycleId == appraisalCycleId && x.EmpId == employeeId && !x.IsDelete)
                .Join(_dbContext.kRAMasters,
                    emp => emp.KRAId,
                    master => master.Id,
                    (emp, master) => new
                    {
                        KRAName = master.Name ?? "Unnamed KRA",
                        Weightage = emp.Weightage ?? 0,
                        Score = emp.Empscore ?? 0
                    })
                .ToListAsync(token);

            return new ChartDataResponse
            {
                Label = data.Select(x => x.KRAName).ToList(),
                Sets = new List<DataSet>
        {
            new DataSet
            {
                Label = "Score",
                Data = data.Select(x => (double)x.Score).ToList()
            },
            new DataSet
            {
                Label = "Weightage",
                Data = data.Select(x => (double)x.Weightage).ToList()
            }
        }
            };
        }

        public async Task<ChartDataResponse> GetGoalsProgress(string appraisalCycleId, string companyId, string employeeId, CancellationToken token)
        {
            var data = await _dbContext.goalEmps
                .Where(x => x.AppraisalCycleId == appraisalCycleId && x.EmpId == employeeId && !x.IsDelete)
                .Select(x => new
                {
                    TaskName = x.TaskName ?? "Unnamed Goal",
                    Progress = x.Progress,
                    Score = x.Empscore ?? 0
                })
                .ToListAsync(token);

            return new ChartDataResponse
            {
                Label = data.Select(x => x.TaskName).ToList(),
                Sets = new List<DataSet>
        {
            new DataSet
            {
                Label = "Progress %",
                Data = data.Select(x => (double)x.Progress).ToList()
            },
            new DataSet
            {
                Label = "Score",
                Data = data.Select(x => (double)x.Score).ToList()
            }
        }
            };
        }

        public async Task<ChartDataResponse> GetCompetencyAnalysis(string appraisalCycleId, string companyId, string employeeId, CancellationToken token)
        {
            var data = await _dbContext.employeeCompetencies
                .Where(x => x.AppraisalCycleID == appraisalCycleId && x.EmpID == employeeId && !x.IsDelete)
                .Select(x => new
                {
                    CompetencyName = x.CompetencyName ?? "Unnamed",
                    Weightage = x.Weightage,
                    Achievement = x.AchievementPercentage ?? 0
                })
                .ToListAsync(token);

            return new ChartDataResponse
            {
                Label = data.Select(x => x.CompetencyName).ToList(),
                Sets = new List<DataSet>
        {
            new DataSet
            {
                Label = "Achievement %",
                Data = data.Select(x => (double)x.Achievement).ToList()
            },
            new DataSet
            {
                Label = "Weightage",
                Data = data.Select(x => (double)x.Weightage).ToList()
            }
        }
            };
        }

        public async Task<ChartDataResponse> GetProjectContributions(string appraisalCycleId, string companyId, string employeeId, CancellationToken token)
        {
            var data = await _dbContext.projectContributors
                .Where(x => x.ContributorId == employeeId && !x.IsDelete)
                .Join(_dbContext.projectappraisals.Where(p => p.AppraisalCycleId == appraisalCycleId),
                    contrib => contrib.ProjectAppraisalId,
                    project => project.Id,
                    (contrib, project) => new
                    {
                        ProjectName = project.ProjectName ?? "Unnamed Project",
                        EffortPercentage = contrib.EffortPercentage ?? 0,
                        Score = contrib.Empscore ?? 0
                    })
                .ToListAsync(token);

            return new ChartDataResponse
            {
                Label = data.Select(x => x.ProjectName).ToList(),
                Sets = new List<DataSet>
        {
            new DataSet
            {
                Label = "Effort %",
                Data = data.Select(x => (double)x.EffortPercentage).ToList()
            },
            new DataSet
            {
                Label = "Score",
                Data = data.Select(x => (double)x.Score).ToList()
            }
        }
            };
        }

        public async Task<ChartDataResponse> GetProductionMetrics(string appraisalCycleId, string companyId, string employeeId, CancellationToken token)
        {
            var data = await _dbContext.productionRecords
                .Where(x => x.AppraisalCycleId == appraisalCycleId && x.EmpID == employeeId && !x.IsDelete)
                .Select(x => new
                {
                    ProductionItem = x.ProductionItem ?? "Unnamed Item",
                    Achievement = x.AchievementPercentage ?? 0,
                    Efficiency = x.EfficiencyRate ?? 0
                })
                .ToListAsync(token);

            return new ChartDataResponse
            {
                Label = data.Select(x => x.ProductionItem).ToList(),
                Sets = new List<DataSet>
        {
            new DataSet
            {
                Label = "Achievement %",
                Data = data.Select(x => (double)x.Achievement).ToList()
            },
            new DataSet
            {
                Label = "Efficiency Rate",
                Data = data.Select(x => (double)x.Efficiency).ToList()
            }
        }
            };
        }

        public async Task<ChartDataResponse> GetModuleScoreComparison(string appraisalCycleId, string companyId, CancellationToken token)
        {
            // Get average scores by module across all employees
            var data = await _dbContext.appraisalEmployeeModuleScores
                .Where(x => x.AppraisalCycleId == appraisalCycleId && !x.IsDelete)
                .GroupBy(x => x.ModuleName)
                .Select(g => new
                {
                    ModuleName = g.Key.ToString(),
                    AverageScore = g.Average(x => x.AverageScore ?? 0),
                    EmployeeCount = g.Count()
                })
                .ToListAsync(token);

            return new ChartDataResponse
            {
                Label = data.Select(x => x.ModuleName).ToList(),
                Sets = new List<DataSet>
        {
            new DataSet
            {
                Label = "Average Score",
                Data = data.Select(x => x.AverageScore).ToList()
            },
            new DataSet
            {
                Label = "Employee Count",
                Data = data.Select(x => (double)x.EmployeeCount).ToList()
            }
        }
            };
        }
    }
}
