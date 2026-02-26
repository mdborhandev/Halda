using Halda.Core.DTO.Attendance;
using Halda.Core.Models;
using Halda.Core.Models.Attendance;
using Halda.Core.Models.AttendanceTemp;
using Halda.Core.Models.Budgeting;
using Halda.Core.Models.Hierarchy;
using Halda.Core.Models.Learning;
using Halda.Core.Models.Offboarding;
using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Payroll;
using Halda.Core.Models.Performance;
using Halda.Core.Models.PreOnboarding;
using Halda.Core.Models.Process;
using Halda.Core.Models.Report;
using Halda.Core.Models.Setting_Configuration;
using Halda.Core.Models.System;
using Halda.Core.Models.Variable;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Persistence
{
    public class HaldaDbContext : DbContext
    {

        public HaldaDbContext(DbContextOptions<HaldaDbContext> options) : base(options)
        {

        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<JobPost>()
                .HasMany(j => j.JobMileStones)
                .WithOne(m => m.JobPosts)
                .HasForeignKey(m => m.JobPostId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<JobDescriptionTemplate>()
                .HasMany(j => j.Milestones)
                .WithOne(m => m.JobDescriptionTemplate)
                .HasForeignKey(m => m.JobDescriptionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ApplicantAssignment>()
                .HasOne(a => a.Assignment)
                .WithMany()
                .HasForeignKey(a => a.AssignmentId)
                .OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<AttendanceProcessedDataVM>(entity =>
            {
                // Tell EF this is an existing table/view
                entity.ToTable("attendanceprocesseddata", t => t.ExcludeFromMigrations());
                // If it's a view, specify it has no key
                entity.HasNoKey();
            });

            modelBuilder.Entity<RawDataMainVM>(entity =>
            {
                // Tell EF this is an existing table/view
                entity.ToTable("rawdatamain", t => t.ExcludeFromMigrations());
                // If it's a view, specify it has no key
                entity.HasNoKey();
            });
            //modelBuilder.Entity<Budget>()
            //   .HasKey(b => new { b.DeptId, b.DesgId, b.FiscalYear, b.StartDate, b.EndDate });




            //modelBuilder.Entity<Country>()
            //    .HasMany(e => e.States)
            //    .WithOne(e => e.StateCountry)
            //    .HasForeignKey(e => e.StateId)
            //    .IsRequired(false);

            //modelBuilder.Entity<State>()
            //    .HasMany(e=> e.Cities)
            //    .WithOne(e=> e.StateCity)
            //    .HasForeignKey(e=> e.CityId)
            //    .IsRequired(false);

            //modelBuilder.Entity<Country>()
            //    .HasMany(e => e.Companies)
            //    .WithOne(e => e.Country)
            //    .HasForeignKey(e => e.CountryId)
            //    .IsRequired(false);

            //modelBuilder.Entity<Cat_Type>()
            //    .HasMany(e=> e.Cat_Variables)
            //    .WithOne(e=> e.Cat_Type)
            //    .HasForeignKey(e=> e.Cat_TypeId)
            //    .IsRequired(false); 

            //modelBuilder.Entity<Company>()
            //    .HasMany(e=> e.Cat_Variable)
            //    .WithOne(e=>e.Company)
            //    .HasForeignKey(e=> e.CompanyId)
            //    .IsRequired(false);

            //modelBuilder.Entity<Company>()  
            //    .HasMany(e=> e.Milestones)
            //    .WithOne(e=> e.Company)
            //    .HasForeignKey(e=> e.CompanyId)
            //    .IsRequired(false);

            ////modelBuilder.Entity<Cat_Variable>()
            ////    .HasMany(e=> e.Milestones)
            ////    .WithOne(e=> e.Cat_Variable)
            ////    .HasForeignKey(e=>e.Variable_Id)
            ////    .IsRequired(false);

            //modelBuilder.Entity<Cat_Type>()
            //   .HasMany(e => e.Milestones)
            //   .WithOne(e => e.Cat_Type)
            //   .HasForeignKey(e => e.Type_Id)
            //   .IsRequired(false);
            //modelBuilder.Entity<JobApplication>()
            //.Property(j => j.Skills)
            //.HasColumnType("jsonb");
        }




        #region Company

        public DbSet<Country> Countries { get; set; }
        public DbSet<Company> Companys { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Designation> Designations { get; set; }
        public DbSet<Section> Sections { get; set; }
        public DbSet<Line> Lines { get; set; }
        public DbSet<Floor> Floors { get; set; }
        public DbSet<City> Citys { get; set; }
        public DbSet<State> States { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Grade> Grades { get; set; }
        public DbSet<Unit> Units { get; set; }
        public DbSet<Bank> Banks { get; set; }
        public DbSet<Bankbranch> BankBranches { get; set; }
        public DbSet<Stamp> Stamps { get; set; }
        public DbSet<SubSection> SubSections { get; set; }
        public DbSet<EmployeeChecklistAdmin> EmployeeChecklistAdmins { get; set; }
        public DbSet<District> Districts { get; set; }
        public DbSet<PoliceStation> policeStations { get; set; }
        public DbSet<PostOffice> PostOffices { get; set; }
        public DbSet<Verification> Verifications { get; set; }
        public DbSet<AllowanceTemplate> AllowanceTemplates { get; set; }
        public DbSet<EmailConfig> EmailConfigs { get; set; }
        public DbSet<ApprovalLevel> approvalLevels { get; set; }
        public DbSet<SubApprovalLevel> subApprovalLevels { get; set; }
        public DbSet<Busstop> busstops { get; set; }
        public DbSet<Processlock> processlocks { get; set; }
        public DbSet<FiscalDay> fiscalDays { get; set; }
        public DbSet<FiscalMonth> fiscalMonths { get; set; }
        public DbSet<SalarySetup> salarySetups { get; set; }
        public DbSet<AttendanceAndLeaveSetup> AttendanceAndLeaveSetups { get; set; }
        public DbSet<ApprovalData> approvalDatas { get; set; }
        public DbSet<ResourceTemplates> resourceTemplates { get; set; }
        public DbSet<DocumentTemplate> documentTemplates { get; set; }
        public DbSet<EmpDocument> empDocuments { get; set; }
        public DbSet<OffboardingChecklist> offboardingChecklists { get; set; }
        public DbSet<AllowanceVariable> allowanceVariables { get; set; }
        public DbSet<AttendanceBonusSetting> attendanceBonusSettings { get; set; }
        public DbSet<AbsentDeduction> absentDeductions { get; set; }
        public DbSet<LateDeduction> lateDeductions { get; set; }
        public DbSet<ExpatDocumentTemplate> ExpatDocumentTemplates { get; set; }
        public DbSet<EmpHrEmail> EmpHrEmails { get; set; }
        public DbSet<FormLabel> formLabels { get; set; }
        public DbSet<LabelInfo> labelInfo { get; set; }
        public DbSet<BuyerOTSetting> BuyerOTSettings { get; set; }
        public DbSet<QueryProcessHistory> QueryProcessHistories { get; set; }

        #endregion


        #region Pre-onboarding Module

        public DbSet<Applicant> Applicants { get; set; }
        public DbSet<ApplicantAssignment> ApplicantsAssignments { get; set; }
        public DbSet<Assignment> Assignments { get; set; }
        public DbSet<JobApplication> JobApplications { get; set; }
        public DbSet<JobDescriptionTemplate> JobDescriptionTemplates { get; set; }
        public DbSet<ApplicantApplicationStatus> ApplicantApplicationStatus { get; set; }
        public DbSet<JobMileStone> JobMileStones { get; set; }
        public DbSet<JobPost> JobPosts { get; set; }
        public DbSet<Milestone> MileStones { get; set; }
        public DbSet<Resume> Resumes { get; set; }
        public DbSet<RecruitmentVariable> RecruitmentVariables { get; set; }

        public DbSet<Project> Projects { get; set; }
        public DbSet<Certification> Certifications { get; set; }
        public DbSet<Skill> Skills { get; set; }
        public DbSet<WorkExperience> WorkExperiences { get; set; }
        public DbSet<Education> Educations { get; set; }
        // public DbSet<ApplicantDoc> ApplicantDocs { get; set; }
        public DbSet<PreonboardingQuiz> PreonboardingQuizzes { get; set; }


        #endregion


        #region Onboarding Module

        public DbSet<Employee> Employees { get; set; }
        public DbSet<EmpEdu> EmpEdus { get; set; }
        public DbSet<EmployeeAddress> EmployeeAddresses { get; set; }
        public DbSet<EmployeeBank> EmployeeBanks { get; set; }
        public DbSet<EmployeeTax> EmployeeTaxs { get; set; }
        public DbSet<EmpContractPeriod> EmpContractPeriod { get; set; }
        public DbSet<EmployeeTeam> EmployeeTeams { get; set; }
        public DbSet<EmployeeDocument> EmployeeDocuments { get; set; }
        public DbSet<EmployeeChecklist> EmployeeChecklists { get; set; }
        public DbSet<EmpResource> EmpResources { get; set; }
        public DbSet<EmpContactInfo> EmpContactInfos { get; set; }

        //public DbSet<EmployeeBank> EmployeeBanks { get; set; }
        //public DbSet<EmployeeTax> EmployeeTaxes { get; set; }
        //public DbSet<EmployeeAsset> EmployeeAssets { get; set; }

        public DbSet<EmpSkill> EmpSkills { get; set; }
        public DbSet<EmpVerification> EmpVerifications { get; set; }
        public DbSet<EmpAllowance> EmpAllowances { get; set; }
        public DbSet<ExpatDocuments> ExpatDocuments { get; set; }
        public DbSet<SkillMaster> SkillMasters { get; set; }
        public DbSet<SkillTemplate> SkillTemplates { get; set; }
        public DbSet<EmpSkillPerformance> EmpSkillPerformances { get; set; }


        #endregion

        #region Attendance Module
        public DbSet<Leave> Leaves { get; set; }
        public DbSet<Shift> Shifts { get; set; }
        public DbSet<Holidays> Holidays { get; set; }
        public DbSet<EmpLeaveAdjust> EmpLeaveAdjusts { get; set; }
        public DbSet<ShiftAdjust> ShiftAdjusts { get; set; }
        public DbSet<EmpLeaveAvail> EmpLeaveAvails { get; set; }
        public DbSet<EmpLeaveBalance> EmpLeaveBalances { get; set; }
        public DbSet<RawDataUpload> RawDataUploads { get; set; }
        public DbSet<RawDataUploadApp> RawDataUploadApp { get; set; }
        public DbSet<Empweekdays> Empweekdays { get; set; }
        public DbSet<Comweekdays> Comweekdays { get; set; }
        public DbSet<FixedAttendance> FixedAttendances { get; set; }
        public DbSet<AttendanceProcessedDataVM> attendanceprocesseddata { get; set; }
        public DbSet<RawDataMainVM> rawdatamain { get; set; }
        public DbSet<OvertimeSettings> OvertimeSettings { get; set; }
        public DbSet<EmpOvertime> EmpOvertimes { get; set; }
        public DbSet<EmpParentalLeave> EmpParentalLeaves { get; set; }
        public DbSet<LeavesDev> leaves_dev { get; set; }
        public DbSet<EmpleavebalancesDev> empleavebalances_dev { get; set; }


        #endregion

        public DbSet<VariableData> VariableData { get; set; }
        public DbSet<DocTypeModel> DocType { get; set; }
        public DbSet<DocPrefixModel> DocPrefix { get; set; }
        public DbSet<ColumnFilterModel> ColumnFilter { get; set; }
        public DbSet<DyDashBoardModel> DyDashBoard { get; set; }
        public DbSet<DyVariableModel> DyVariable { get; set; }
        public DbSet<DashBoardLayoutOrder> DashBoardLayoutOrder { get; set; }



        #region ManPower&Budgeting Module
        public DbSet<RequisitionQuestionTemplate> RequisitionQuestionTemplates { get; set; }
        public DbSet<RequisitionTemplateQuestion> RequisitionTemplateQuestions { get; set; }
        public DbSet<Requisition> Requisitions { get; set; }
        public DbSet<RequisitionQuestion> RequisitionQuestions { get; set; }
        public DbSet<HiringBudget> HiringBudget { get; set; }
        //public DbSet<Approver> Approvers { get; set; }

        public DbSet<HiringBudgetTemplate> HiringBudgetTemplates { get; set; }
        public DbSet<HiringBudgetStage> HiringBudgetStages { get; set; }
        public DbSet<HiringBudgetCategory> HiringBudgetCategories { get; set; }
        public DbSet<HiringBudgetItem> HiringBudgetItems { get; set; }

        public DbSet<EmpSalary> EmpSalarys { get; set; }

        public DbSet<Forecasting> Forecastings { get; set; }
        public DbSet<Budget> Budgets { get; set; }

        #endregion


        #region Payroll and Finance
        public DbSet<SalaryColumn> SalaryColumns { get; set; }
        public DbSet<SalaryComponent> SalaryComponents { get; set; }
        public DbSet<SalaryTemplateName> salaryTemplateNames { get; set; }
        public DbSet<SalaryTemplate> salaryTemplates { get; set; }
        public DbSet<EmployeeSalaryComponent> EmployeeSalaryComponents { get; set; }
        public DbSet<Emp_Sal> Emp_Sals { get; set; }
        public DbSet<Emp_Sal_Calculation> emp_Sal_Calculations { get; set; }
        public DbSet<LoanMain> LoanMains { get; set; }
        public DbSet<LoanRequest> LoanRequests { get; set; }
        public DbSet<LoanHalt> LoanHalts { get; set; }
        public DbSet<LoanReturn> LoanReturns { get; set; }
        public DbSet<LoanSetup> LoanSetups { get; set; }
        public DbSet<Increment> Increments { get; set; }
        //public DbSet<Promotion> Promotions { get; set; }
        public DbSet<LoanInstallment> LoanInstallments { get; set; }
        public DbSet<SalaryTemplateComponent> SalaryTemplateComponents { get; set; }
        public DbSet<Emp_Sal_Component> Emp_Sal_Components { get; set; }
        public DbSet<PreProcessChecklist> PreProcessChecklists { get; set; }
        public DbSet<EmpAttendanceBonus> EmpAttendanceBonuss { get; set; }
        public DbSet<LoanInterestUpdate> LoanInterestUpdates { get; set; }
        public DbSet<SalaryHold> SalaryHolds { get; set; }
        public DbSet<EmpProvidentFund> EmpProvidentFunds { get; set; }
        #endregion

        #region Offboarding Module
        public DbSet<HandoverItems> HandoverItems { get; set; }
        public DbSet<HandoverCategory> HandoverCategories { get; set; }
        public DbSet<HandoverTemplate> HandoverTemplates { get; set; }
        public DbSet<ResignRequest> ResignRequests { get; set; }
        public DbSet<OffboardDoc> OffboardDocs { get; set; }
        public DbSet<ExitInterview> ExitInterviews { get; set; }
        public DbSet<ExitInterviewTemplate> ExitInterviewTemplates { get; set; }
        public DbSet<HandoverStage> HandoverStage { get; set; }
        public DbSet<HandoverDepartments> HandoverDepartments { get; set; }
        public DbSet<EmpRelease> EmpReleases { get; set; }
        public DbSet<UserHandoverTemplate> UserHandoverTemplates { get; set; }
        public DbSet<UserHandoverDepartments> UserHandoverDepartments { get; set; }
        public DbSet<UserHandoverStage> UserHandoverStages { get; set; }
        public DbSet<UserHandoverCategory> UserHandoverCategories { get; set; }
        public DbSet<UserHandoverItems> UserHandoverItems { get; set; }

        public DbSet<FinalSettlement> FinalSettlements { get; set; }
        public DbSet<UserOffboardChecklist> UserOffboardChecklists { get; set; }
       // public DbSet<UserFinalSettlement> UserFinalSettlements { get; set; }
        public DbSet<NewComponent> NewComponents { get; set; }
        public DbSet<Settlement_Process_Data> Settlement_Process_Datas { get; set; }

        public DbSet<fixedcomponent> Fixedcomponents { get; set; }
        public DbSet<settlement_setup_TEST> settlement_setup_TESTs { get; set; }
        public DbSet<ExitInterviewTemplateDetails> ExitInterviewTemplateDetails { get; set; }
        public DbSet<HandoverTemplateDetails> HandoverTemplateDetails { get; set; }
        public DbSet<FinalSettlementDetails> FinalSettlementDetails { get; set; }
        public DbSet<Arrear> arrear { get; set; }

        #endregion

        #region learing&Development
        public DbSet<CareerPath> CareerPath { get; set; }

        public DbSet<CareerProgress> CareerProgress { get; set; }
        public DbSet<Course> Course { get; set; }
        public DbSet<CourseModule> CourseModule { get; set; }
        public DbSet<EmployeeCourse> EmployeeCourse { get; set; }
        public DbSet<EmployeeTraining> EmployeeTraining { get; set; }
        public DbSet<Paths> Paths { get; set; }
        public DbSet<Training> Training { get; set; }
        public DbSet<TrainingModule> TrainingModule { get; set; }
        public DbSet<TrainingModuleStatus> TrainingModuleStatus { get; set; }
        public DbSet<EmployeeCareerpath> EmployeeCareerpath { get; set; }

        public DbSet<Assessment> assessments { get; set; }
        public DbSet<FAQ> FAQ { get; set; }
        public DbSet<CourseMaterial> courseMaterials { get; set; }
        public DbSet<EmployeeCourseMaterial> employeeCourseMaterials { get; set; }
        public DbSet<CourseInstructor> courseInstructors { get; set; }
        public DbSet<SupervisorReview> supervisorReviews { get; set; }
        public DbSet<EmployeeCourseModule> employeeCourseModules { get; set; }
        public DbSet<ExpertReview> ExpertReview { get; set; }
        public DbSet<Reocurrence> Reocurrence { get; set; }


        //! Add by Mobile Team
        public DbSet<EmpExpense> EmpExpenses { get; set; }

        #endregion


        #region SalaryProcess
        public DbSet<SalaryProcessedData> SalaryProcessedDatas { get; set; }
        public DbSet<SalaryProcessedData_Buyer> SalaryProcessedData_Buyers { get; set; }
        #endregion

        #region Report Module

        public DbSet<ReportModel> Reports { get; set; }
        public DbSet<ReportTemplate> reportTempletes { get; set; }
        public DbSet<ReportGroupModel> ReportGroup { get; set; }
        public DbSet<ReportUserTrackingModel> ReportUserTracking { get; set; }
        public DbSet<ReportPermission> ReportPermissions { get; set; }
        public DbSet<ReportArchive> ReportArchives { get; set; }


        #endregion

        #region Hierarchy
        public DbSet<OrganizationHierarchy> OrganizationHierarchy { get; set; }
        public DbSet<ProjectHierarchy> ProjectHierarchy { get; set; }
        public DbSet<TeamHierarchy> TeamHierarchy { get; set; }
        //public DbSet<EmployeeHierarchy> employeeHierarchies { get; set; }
        #endregion

        #region System
        public DbSet<HelpLinkInfo> HelpLinks { get; set; }

        #endregion

        #region Performance
        public DbSet<KRAMaster> kRAMasters { get; set; }
        public DbSet<KRATemplate> kRATemplates { get; set; }
        public DbSet<KRAEmp> kRAEmps { get; set; }
        public DbSet<GoalEmp> goalEmps { get; set; }
        public DbSet<AppraisalCycle> appraisalCycles { get; set; }
        public DbSet<AppraisalCycleDocument> appraisalCycleDocuments { get; set; }
        public DbSet<AppraisalCycleModuleConfig> appraisalCycleModuleConfigs { get; set; }
        public DbSet<AppraisalCycleEmployee> appraisalCycleEmployees { get; set; }
        public DbSet<AppraisalReviewer> appraisalReviewers { get; set; }
        public DbSet<AppraisalModuleScoreDetail> appraisalModuleScoreDetails { get; set; }
        public DbSet<AppraisalEmployeeModuleScore> appraisalEmployeeModuleScores { get; set; }
        public DbSet<AppraisalEmployeeScore> appraisalEmployeeScores { get; set; }
        public DbSet<AppraisalReviewerScore> appraisalReviewerScores { get; set; }
        public DbSet<KRAvsGoal> kRAvsGoals { get; set; }
        public DbSet<ProjectAppraisal> projectappraisals { get; set; }
        public DbSet<ProjectContributor> projectContributors { get; set; }
        public DbSet<ProductionTemplate> productionTemplates { get; set; }
        public DbSet<ProductionRecord> productionRecords { get; set; }
        public DbSet<CompetencyTemplate> competenciesTemplates { get; set; }
        public DbSet<EmployeeCompetency> employeeCompetencies { get; set; }
        public DbSet<Feedback> feedbacks { get; set; }
        public DbSet<EmployeeSummary> employeeSummaries { get; set; }
        public DbSet<SummaryQuestionnaireTemplate> summaryQuestionnaireTemplate { get; set; }
        public DbSet<SummaryQuestionnaire> summaryQuestions { get; set; }
        public DbSet<DisciplineTemplate> disciplineTemplates { get; set; }
        public DbSet<EmployeeDiscipline> employeeDisciplines { get; set; }
        public DbSet<SalaryImpact> salaryImpacts { get; set; }
        public DbSet<SalaryIncrementTemplate> SalaryIncrementTemplates { get; set; }
        public DbSet<SalaryIncrementTemplateRule> SalaryIncrementTemplateRules { get; set; }
        public DbSet<SalaryIncrementTemplateAssignment> SalaryIncrementTemplateAssignments { get; set; }
        public DbSet<AttendanceRecord> attendanceRecords { get; set; }
        public DbSet<KPIMaster> kPIMasters { get; set; }
        public DbSet<KPITemplate> KPITemplates { get; set; }
        public DbSet<KPIEmployee> kPIEmployees { get; set; }
        public DbSet<AppraisalDocumentModule> appraisalDocumentModules { get; set; }
        public DbSet<PerformanceBoxConfig> performanceBoxConfigs { get; set; }
        public DbSet<PerformanceBoxSetup> performanceBoxSetups { get; set; }
        public DbSet<RatingConfig> ratingConfigs { get; set; }

        public DbSet<PmsQuestionnaireTemplate> PmsQuestionnaireTemplates { get; set; }
        public DbSet<PmsQuestionnaireTemplateQuestion> PmsQuestionnaireTemplateQuestions { get; set; }
        public DbSet<PmsQuestionnaireTemplateAssignment> PmsQuestionnaireTemplateAssignments { get; set; }

        #endregion

        #region Process
        public DbSet<FestivalBonusProcessData> FestivalBonusProcessDatas { get; set; }
        public DbSet<MaternityLeaveSettings> MaternityLeaveSettings { get; set; }
        public DbSet<MaternityLeave> MaternityLeave { get; set; }
        public DbSet<EarnedLeave> EarnedLeave { get; set; }
        public DbSet<EarnedLeaveSettings> EarnedLeaveSettings { get; set; }
        public DbSet<HolidayAllowanceSetup> HolidayAllowanceSetups { get; set; }
        public DbSet<EmployeeHolidayAllowance> EmployeeHolidayAllowances { get; set; }
        public DbSet<SalaryTaxConfiguration> SalaryTaxConfiguration { get; set; }
        public DbSet<EmployeeSalaryTax> EmployeeSalaryTax { get; set; }
        public DbSet<CasualSalary> CasualSalaries { get; set; }
        public DbSet<CasualSalarySetting> CasualSalarySettings { get; set; }
        public DbSet<ManualSalary> ManualSalaries { get; set; }
        public DbSet<AdvanceSalary> AdvanceSalaries { get; set; }
        public DbSet<AdvanceSalarySetting> advancesalarysettings { get; set; }
        public DbSet<NeedToProcess> NeedToProcess { get; set; }

        #endregion
    }
}
