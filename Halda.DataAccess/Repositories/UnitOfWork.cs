using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Implementation;
using Halda.DataAccess.Repositories.Implementation.PerformanceRepository;
using Halda.DataAccess.Repositories.Interface;
using Halda.DataAccess.Repositories.Interface.PerformanceInterface;
using Microsoft.EntityFrameworkCore;
namespace Halda.DataAccess.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        protected readonly DbContext _DbContext;


        #region Repositories
        public ICompanyRepository companyRepository { get; private set; }
        public IUserRepository userRepository { get; private set; }
        public IDesignationRepository designationRepository { get; private set; }
        public IRecruitmentVariableRepository recruitmentVariableRepository { get; private set; }
        public IJobDescriptionTemplateRepository jobDescriptionTemplateRepository { get; private set; }
        public IJobPostRepository jobPostRepository { get; private set; }
        public IApplicantRepository applicantRepository { get; private set; }
        public IEmployeeRepository employeeRepository { get; private set; }
        public IAssignmentRepository assignmentRepository { get; private set; }
        public IAssessmentRepository assessmentRepository { get; private set; }
        public IEmployeeEducationRepository employeeeduRepository { get; private set; }
        public IEmployeeAddressRepository employeeAddRepo { get; private set; }
        public IDepartmentRepository departmentRepository { get; private set; }
        public ISectionRepository sectionRepository { get; private set; }
        public ILineRepository lineRepository { get; private set; }
        public IFloorRepository floorRepository { get; private set; }
        public IVariableRepository variableRepository { get; private set; }
        public IEmployeeBankRepository employeeBankRepository { get; private set; }
        public IEmployeeTaxRepository employeeTaxRepository { get; private set; }
        public ILeaveRepository leaveRepository { get; private set; }
        public IEmpOrganizationRepository empOrganizationRepository { get; private set; }
        public IShiftRepository shiftRepository { get; private set; }
        public IHolidayRepository holidayRepository { get; private set; }
        public ITeamMemberRepository teamMemberRepository { get; private set; }
        public IBankDetailsRepository bankDetailsRepository { get; private set; }
        public ITaxDetailsRepository taxDetailsRepository { get; private set; }
        public ILeaveAdjustRepository leaveAdjustRepository { get; private set; }
        public IDocumentRepository documentRepository { get; private set; }
        public IForecastingRepository forecastingRepository { get; private set; }
        public IBudgetingRepository budgetingRepository { get; private set; }
        public IHiringBudgetTemplateRepository hiringBudgetTemplateRepository { get; private set; }
        public IRequisitionRepository requisitionRepository { get; private set; }
        public IShiftAdjustRepository shiftAdjustRepository { get; private set; }
        public IEmpLeaveableRepository empLeaveableRepository { get; private set; }
        public IEmpLeaveBalanceRepository empLeaveBalanceRepository { get; private set; }
        public IApplicantApplicationRepository applicantApplicationRepository { get; private set; }
        public IEmpChecklistRepository empChecklistRepository { get; private set; }
        public IHandOverTemplateRepository handoverTemplateRepository { get; private set; }
        public IExitInterviewRepository exitInterviewRepository { get; private set; }
        public ITrainingModuleStatusRepository trainingModuleStatusRepository { get; private set; }
        public ITrainingModuleRepository trainingModuleRepository { get; private set; }
        public ITrainingRepository trainingRepository { get; private set; }
        public IPathsRepository pathsRepository { get; private set; }
        public IEmplopyeeTrainingRepository employeeTrainingRepository { get; private set; }
        public IEmployeeCourseRepository employeeCourseRepository { get; private set; }
        // public ICourseModuleStatusRepository courseModuleStatusRepository { get; private set; }
        public ICourseModuleRepository courseModuleRepository { get; private set; }
        public ICourse_materialRepository course_MaterialRepository { get; private set; }
        public ICourseRepository courseRepository { get; private set; }
        public IFAQRepository fAQRepository { get; private set; }
        public ICareerProgressRepository careerProgressRepository { get; private set; }
        public ICareerPathRepository careerPathRepository { get; private set; }
        public IResignRequestRepository resignRequestRepository { get; private set; }
        public IOffboardDocRepository offboardDocRepository { get; private set; }
        public ISalaryAdditionRepository SalaryAdditionRepository { get; private set; }
        public ISalaryComponentRepository salaryComponentRepository { get; private set; }
        public ISalaryColumnRepository salaryColumnRepository { get; private set; }
        public ISalaryTemplateRepository salaryTemplateRepository { get; private set; }
        public ISalaryTemplateNameRepository salaryTemplateNameRepository { get; private set; }
        public ISalaryTemplateComponentRepository salaryTemplateComponentRepository { get; private set; }
        public IEmpSalCalculationRepository empSalCalculationRepository { get; private set; }
        public IEmpSalRepository empSalRepository { get; private set; }
        public IEmpSalComponentRepository empSalComponentRepository { get; private set; }
        public ISalaryProcessedDataRepository salaryProcessedDataRepository { get; private set; }
        public ISalaryProcessedData_BuyerRepository salaryProcessedData_BuyerRepository { get; private set; }
        public IIncrementRepository incrementRepository { get; private set; }
        public ISalaryHoldRepository salaryHoldRepository { get; private set; }
        public IRawDataUploadRepository RawDataUploadRepository { get; private set; }
        public IGradeRepostiory gradeRepostiory { get; private set; }
        public IUnitRepository unitRepository { get; private set; }
        public IBankRepository bankRepository { get; private set; }
        public IStampRepository stampRepository { get; private set; }
        public ISubSectionRepository subSectionRepository { get; private set; }
        public IEmpSkillRepository empSkillRepository { get; private set; }
        public IEmployeeChecklistAdminRepository empChecklistAdminRepository { get; private set; }
        public IEmpReleaseRepository empReleaseRepository { get; private set; }
        public IUserHandoverTemplateRepository userHandoverTemplateRepository { get; private set; }
        public IPostOfficeRepository postOfficeRepository { get; private set; }
        public IDistrictRepository districtRepository { get; private set; }
        public IPoliceStationRepository policeStationRepository { get; private set; }
        public ICountryRepository countryRepository { get; private set; }
        public IVerificationRepository verificationRepository { get; private set; }
        public IEmpVerificationsRepository empVerificationsRepository { get; private set; }
        public IAllowanceRepository allowanceRepository { get; private set; }
        public IEmpAllowanceRepository empAllowanceRepository { get; private set; }
        public IExpenseRepository expenseRepository { get; private set; }
        public IEmpweekdaysRepository empweekdaysRepository { get; private set; }
        public IEmailConfigRepository emailConfigRepository { get; private set; }
        public IExpatDocumentRepository expatDocumentRepository { get; private set; }
        public IApprovalLevelRepository approvalLevelRepository { get; private set; }
        public IsubapprovalLevelRepository subapprovalLevelRepository { get; private set; }
        public ILoanManagementRepository loanManagementRepository { get; private set; }
        public IFixedAttendanceRepository fixedAttendanceRepository { get; private set; }
        public IBankbranchRepository bankbranchRepository { get; private set; }
        public IProcessLockRepository processLockRepository { get; private set; }
        public IBusStopRepository busstopRepository { get; private set; }
        public IFiscalMonthRepository fiscalMonthRepository { get; private set; }
        public IFiscalDayRepository fiscalDayRepository { get; private set; }
        public IApprovalDataReposiotry approvalDataReposiotry { get; private set; }
        public IResourceTemplatesRepository resourceTemplatesRepository { get; private set; }
        public IEmpResourcesRepository empResourcesRepository { get; private set; }
        public IColumnFilterRepository columnFilterRepository { get; private set; }
        public IDocTypeRepository docTypeRepository { get; private set; }
        public IDocumentPrefixRepository documentPrefixRepository { get; private set; }
        public IEmpContactInfoRepository empContactInfoRepository { get; private set; }
        public IDocumentTemplateRepository documentTemplateRepository { get; private set; }
        public IEmpDocumentRepository empDocumentRepository { get; private set; }
        public IExpertReviewRepository expertReviewRepository { get; private set; }
        public IOffboardingChecklistRepository OffboardingChecklistRepository { get; private set; }
        public ISalarySetupRepository salarySetupRepository { get; private set; }
        public IBuyerOTSettingRepository buyerOTSettingRepository { get; private set; }
        public IAttendanceAndLeaveSetupRepository attendanceAndLeaveSetupRepository { get; private set; }
        public IQueryProcessHistoryRepository queryProcessHistoryRepository { get; private set; }
        public IOvertimeSettingsRepository overtimeSettingsRepository { get; private set; }
        public IEmployee_course_moduleRepository employee_Course_ModuleRepository { get; private set; }
        public IEmployee_course_materialRepository employee_Course_MaterialRepository { get; private set; }
        public ICourseInstructorRepository courseInstructorRepository { get; private set; }
        public IAllowanceVariableRepository allowanceVariableRepository { get; private set; }
        public IDyDashVariableRepository dyDashVariableRepository { get; private set; }
        public IDyDashBoardRepository dyDashBoardRepository { get; private set; }
        public IDashBoardLayoutOrderRepository dashBoardLayoutOrderRepository { get; private set; }

        public IFinalSettlementRepository finalSettlementRepository { get; private set; }
        public IOrganizationHierarchyRepository organizationHierarchyRepository { get; private set; }
        public IProjectHierarchyRepository projectHierarchyRepository { get; private set; }
        public ITeamHierarchyRepository teamHierarchyRepository { get; private set; }
        public IAttendanceBonusRepository attendanceBonusRepository { get; private set; }
        public IEmployeeAttendanceBonusRepository employeeAttendanceBonusRepository { get; private set; }
        public IReportRepository reportRepository { get; private set; }
        public IReportGroupRepository reportGroupRepository { get; private set; }
        public IReportUserTrackingRepository reportUserTrackingRepository { get; private set; }
        public IAbsentDeductionRepository absentDeductionRepository { get; private set; }
        public ILateDeductionRepository lateDeductionRepository { get; private set; }
        public IReocurrenceRepository reocurrenceRepository { get; private set; }
        public IExpatDocTempRepository expatDocTempRepository { get; private set; }
        public IHelpLinkInfoRepository helpLinkInfoRepository { get; private set; }
        public ISkillMasterRepository skillMasterRepository { get; private set; }
        public IKRAMasterRepository kraMasterRepository { get; private set; }
        public IKPIMasterRepository kpiMasterRepository { get; private set; }
        public IKRATemplateRepository kraTemplateRepository { get; private set; }
        public IKPITemplateRepository kpiTemplateRepository { get; private set; }
        public ISKILLTemplateRepository skillTemplateRepository { get; private set; }
        public IEmpKRARepository empKRARepository { get; private set; }
        public IGoalEmpRepository goalEmpRepository { get; private set; }
        public IAppraisalCycleRepository appraisalCycleRepository { get; private set; }
        public IAppraisalCycleModuleConfigRepository appraisalCycleModuleConfigRepository { get; private set; }
        public IAppraisalCycleEmployeeRepository appraisalCycleEmployeeRepository { get; private set; }
        public IAppraisalReviewerRepository appraisalReviewerRepository { get; private set; }
        public IAppraisalModuleScoreDetailRepository appraisalModuleScoreDetailRepository { get; private set; }
        public IAppraisalCycleDocumentRepository appraisalCycleDocumentRepository { get; private set; }
        public IKRAvsGoalRepository kRAvsGoalRepository { get; private set; }
        public IProjectAppraisalRepository projectappraisalRepository { get; private set; }
        public IProjectContributorRepository projectcontributorRepository { get; private set; }
        public IEmpHrMailRepository empHrMailRepository { get; private set; }
        public IFormLabelRepository formLabelRepository { get; private set; }
        public IPreonboardingQuizRepository preonboardingQuizRepository { get; private set; }
        public ICompetencyTemplatesRepository competencyTemplatesRepository { get; private set; }
        public IAttendanceRecordRepository attendanceRecordRepository { get; private set; }
        public IProductionTemplatesRepository productionTemplatesRepository { get; private set; }
        public IDisciplineTemplatesRepository disciplineTemplatesRepository { get; private set; }
        public ISummaryQuestionnaireRepository summaryQuestionnaireRepository { get; private set; }
        public IEmpDisciplineRepository empDisciplineRepository { get; private set; }
        public IEmpCompetencyRepository empCompetencyRepository { get; private set; }
        public ILeavesDevRepository leavesDevRepository { get; private set; }
        public IEmpLeaveBalancesDevRepository empLeaveBalancesDevRepository { get; private set; }

        public IKpiEmpRepository kpiEmpRepository { get; private set; }
        public IEmployeeSkillRepository employeeSkillRepository { get; private set; }
        public IEmpProductionRecordRepository empProductionRecordRepository { get; private set; }
        public IReportTemplateRepository reportTemplateRepository { get; private set; }
        public IReportPermissionRepository reportPermissionRepository { get; private set; }
        public IReportArchiveRepository reportArchiveRepository { get; private set; }
        public IAppraisalDocumentModuleRepository appraisalDocumentModuleRepository { get; private set; }
        public IAppraisalEmployeeScoreRepository appraisalEmployeeScoreRepository { get; private set; }
        public IAppraisalEmployeeModuleScoreRepository appraisalEmployeeModuleScoreRepository { get; private set; }
        public IAppraisalReviewerScoreRepository appraisalReviewerScoreRepository { get; private set; }
        public IPerformanceBoxSetupRepository performanceBoxSetupRepository { get; private set; }
        public IPerformanceBoxConfigRepository performanceBoxConfigRepository { get; private set; }
        public ISummaryQuestionnaireTemplateRepository SummaryQuestionnaireTemplateRepository { get; private set; }
        public IEmployeeSummaryRepository employeeSummaryRepository { get; private set; }
        public IFeedbackRepository feedbackRepository { get; private set; }
        public IMaternityLeaveRepository maternityLeaveRespository { get; private set; }
        public IFestivalBonusRepository festivalBonusRepository { get; private set; }
                        public ISalaryImpactRepository salaryImpactRepository { get; private set; }
                        public ISalaryIncrementTemplateRepository SalaryIncrementTemplateRepository { get; private set; }
                        public ISalaryIncrementTemplateRuleRepository SalaryIncrementTemplateRuleRepository { get; private set; }
                        public ISalaryIncrementTemplateAssignmentRepository SalaryIncrementTemplateAssignmentRepository { get; private set; }
                        public IEarnedLeaveRepository earnedLeaveRepository { get; private set; }
        public IEarnedLeaveSettingsRepository earnedLeaveSettingsRepository { get; private set; }
        public IHolidayAllowanceRepository holidayAllowanceRepository { get; private set; }
        public ICasualSalaryRepository casualSalaryRepository { get; private set; }
        public ISalaryTaxRepository salaryTaxRepository { get; private set; }
        public IManualSalaryRepository manualSalaryRepository { get; private set; }  // Add this line
        public IAdvanceSalaryRepository advanceSalaryRepository { get; private set; }
        public INeedToProcessRepository NeedToProcessRepository { get; private set; }
        public IRatingConfigsRepository ratingConfigsRepository { get; private set; }
        public IPerformanceDashboardRepository performanceDashboardRepository { get; private set; }
        public IComweekdaysRepository comweekdaysRepository { get; private set; }
        public IPmsQuestionnaireTemplateRepository pmsQuestionnaireTemplateRepository { get; private set; }
        public IPmsQuestionnaireTemplateQuestionRepository pmsQuestionnaireTemplateQuestionRepository { get; private set; }
        public IPmsQuestionnaireTemplateAssignmentRepository pmsQuestionnaireTemplateAssignmentRepository { get; private set; }
        public IAuditLogRepository auditLogRepository { get; private set; }
        #endregion


        public UnitOfWork(HaldaDbContext context, AuditLogDbContext auditContext)
        {
            _DbContext = context;
            trainingModuleStatusRepository = new TrainingModuleStatusRepository(context);
            trainingModuleRepository = new TrainingModuleRepository(context);
            trainingRepository = new TrainingRepository(context);
            pathsRepository = new PathsRepository(context);
            employeeTrainingRepository = new EmployeeTrainingRepository(context);
            employeeCourseRepository = new EmployeeCourseRepository(context);
            //courseModuleStatusRepository = new CourseModuleStatusRepository(context);
            assessmentRepository = new AssessmentRepository(context);
            courseModuleRepository = new CourseModuleRepository(context);
            assignmentRepository = new AssignmentRepository(context);
            course_MaterialRepository = new Course_materialRepository(context);
            courseRepository = new CourseRepository(context);
            careerProgressRepository = new CareerProgressRepository(context);
            careerPathRepository = new CareerPathRepository(context);
            fAQRepository = new FAQRepository(context);

            companyRepository = new CompanyRepository(context);
            userRepository = new UserRepository(context);
            designationRepository = new DesignationRepository(context);
            recruitmentVariableRepository = new RecruitmentVariableRepository(context);
            jobDescriptionTemplateRepository = new JobDescriptionTemplateRepository(context);
            jobPostRepository = new JobPostRepository(context);
            applicantRepository = new ApplicantRepository(context);
            employeeRepository = new EmployeeRepository(context);
            employeeeduRepository = new EmployeeEducationRepository(context);
            employeeAddRepo = new EmployeeAddressRepository(context);
            departmentRepository = new DepartmentRepository(context);
            sectionRepository = new SectionRepository(context);
            lineRepository = new LineRepository(context);
            floorRepository = new FloorRepository(context);
            variableRepository = new VariableRepository(context);
            employeeBankRepository = new EmployeeBankRepository(context);
            employeeTaxRepository = new EmployeeTaxRepository(context);
            leaveRepository = new LeaveRepository(context);
            empOrganizationRepository = new EmpOrganizationRepository(context);
            teamMemberRepository = new TeamMemberRepository(context);
            shiftRepository = new ShiftRepository(context);
            holidayRepository = new HolidayRepository(context);
            bankDetailsRepository = new BankDetailsRepository(context);
            taxDetailsRepository = new TaxDetailsRepository(context);
            leaveAdjustRepository = new LeaveAdjustRepository(context);
            documentRepository = new DocumentRepository(context);
            forecastingRepository = new ForecastingRepository(context);
            budgetingRepository = new BudgetingRepository(context);

            hiringBudgetTemplateRepository = new HiringBudgetTemplateRepository(context);
            requisitionRepository = new RequisitionRepository(context);

            shiftAdjustRepository = new ShiftAdjustRepository(context);
            assignmentRepository = new AssignmentRepository(context);
            empLeaveableRepository = new EmpLeaveableRepository(context);
            empLeaveBalanceRepository = new EmpLeaveBalanceRepository(context);
            exitInterviewRepository = new ExitInterviewRepository(context);

            applicantApplicationRepository = new ApplicantApplicationRepository(context);
            empChecklistRepository = new EmpChecklistRepository(context);
            resignRequestRepository = new ResignRequestRepository(context);
            SalaryAdditionRepository = new SalaryAdditionRepository(context);
            RawDataUploadRepository = new RawDataUploadRepository(context);
            gradeRepostiory = new GradeRepository(context);
            unitRepository = new UnitRepository(context);
            handoverTemplateRepository = new HandOverTemplateRepository(context);
            bankRepository = new BankRepository(context);
            stampRepository = new StampRepository(context);
            subSectionRepository = new SubSectionRepository(context);
            empSkillRepository = new EmpSkillRepository(context);
            empChecklistAdminRepository = new EmployeeChecklistAdminRepository(context);
            empReleaseRepository = new EmpReleaseRepository(context);
            userHandoverTemplateRepository = new UserHandoverTemplateRepository(context);
            policeStationRepository = new PoliceStationRepository(context);
            postOfficeRepository = new PostOfficeRepository(context);
            districtRepository = new DistrictRepository(context);
            countryRepository = new CountryRepository(context);
            verificationRepository = new VerificationRepository(context);
            empVerificationsRepository = new EmpVerificationsRepository(context);
            allowanceRepository = new AllowanceRepository(context);
            buyerOTSettingRepository = new BuyerOTSettingRepository(context);

            salaryTemplateRepository = new SalaryTemplateRepository(context);
            salaryTemplateNameRepository = new SalaryTemplateNameRepository(context);
            salaryTemplateComponentRepository = new SalaryTemplateComponentRepository(context);
            salaryComponentRepository = new SalaryComponentRepository(context);
            salaryColumnRepository = new SalaryColumnRepository(context);
            empAllowanceRepository = new EmpAllowanceRepository(context);
            empSalCalculationRepository = new EmpSalCalculationRepository(context);
            empSalComponentRepository = new EmpSalComponentRepository(context);
            empSalRepository = new EmpSalRepository(context);
            salaryProcessedDataRepository = new SalaryProcessedDataRepository(context);
            salaryProcessedData_BuyerRepository = new SalaryProcessedData_BuyerRepository(context);
            incrementRepository = new IncrementRepository(context);
            salaryHoldRepository = new SalaryHoldRepository(context);
            //! ExpenseRepository Add by Mobile Team
            expenseRepository = new ExpenseRepository(context);
            empweekdaysRepository = new EmpweekdaysRepository(context);
            emailConfigRepository = new EmailConfigRepository(context);
            expatDocumentRepository = new ExpatDocumentRepository(context);
            approvalLevelRepository = new ApprovalLevelRepository(context);
            subapprovalLevelRepository = new subapprovalLevelRepository(context);
            loanManagementRepository = new LoanManagementRepository(context);
            fixedAttendanceRepository = new FixedAttendanceRepository(context);
            bankbranchRepository = new BankbranchRepository(context);
            processLockRepository = new ProcessLockRepository(context);
            busstopRepository = new BusStopRepository(context);
            fiscalDayRepository = new FiscalDayRepository(context);
            fiscalMonthRepository = new FiscalMonthRepository(context);
            approvalDataReposiotry = new ApprovalDataReposiotry(context);
            resourceTemplatesRepository = new ResourceTemplatesRepository(context);
            empResourcesRepository = new EmpResourcesRepository(context);
            docTypeRepository = new DocTypeRepository(context);
            documentPrefixRepository = new DocumentPrefixRepository(context);
            empContactInfoRepository = new EmpContactInfoRepository(context);
            documentTemplateRepository = new DocumentTemplateRepository(context);
            empDocumentRepository = new EmpDocumentRepository(context);
            expertReviewRepository = new ExpertReviewRepository(context);
            salarySetupRepository = new SalarySetupRepository(context);
            attendanceAndLeaveSetupRepository = new AttendanceAndLeaveSetupRepository(context);
            queryProcessHistoryRepository = new QueryProcessHistoryRepository(context);
            overtimeSettingsRepository = new OvertimeSettingsRepository(context);
            employee_Course_ModuleRepository = new Employee_course_moduleRepository(context);
            employee_Course_MaterialRepository = new Employee_course_materialRepository(context);
            courseInstructorRepository = new CourseInstructorRepository(context);
            OffboardingChecklistRepository = new OffboardingChecklistRepository(context);
            columnFilterRepository = new ColumnFilterRepository(context);
            dyDashVariableRepository = new DyDashVariableRepository(context);
            dyDashBoardRepository = new DyDashBoardRepository(context);
            dashBoardLayoutOrderRepository = new DashBoardLayoutOrderRepository(context);
            finalSettlementRepository = new FinalSettlementRepository(context);
            allowanceVariableRepository = new AllowanceVariableRepository(context);
            reportRepository = new ReportRepository(context);
            reportGroupRepository = new ReportGroupRepository(context);
            reportUserTrackingRepository = new ReportUserTrackingRepository(context);
            organizationHierarchyRepository = new OrganizationHierarchyRepository(context);
            projectHierarchyRepository = new ProjectHierarchyRepository(context);
            teamHierarchyRepository = new TeamHierarchyRepository(context);
            attendanceBonusRepository = new AttendanceBonusRepository(context);
            employeeAttendanceBonusRepository = new EmployeeAttendanceBonusRepository(context);
            empHrMailRepository = new EmpHrMailRepository(context);
            absentDeductionRepository = new AbsentDeductionRepository(context);
            lateDeductionRepository = new LateDeductionRepository(context);
            reocurrenceRepository = new ReocurrenceRepository(context);
            expatDocTempRepository = new ExpatDocTempRepository(context);
            helpLinkInfoRepository = new HelpLinkInfoRepository(context);
            kraMasterRepository = new KRAMasterRepository(context);
            kpiMasterRepository = new KPIMasterRepository(context);
            summaryQuestionnaireRepository = new SummaryQuestionnaireRepository(context);
            SummaryQuestionnaireTemplateRepository = new SummaryQuestionnaireTemplateRepository(context);
            skillMasterRepository = new SkillMasterRepository(context);
            kraTemplateRepository = new KRATemplateRepository(context);
            kpiTemplateRepository = new KPITemplateRepository(context);
            skillTemplateRepository = new SKILLTemplateRepository(context);
            empKRARepository = new EmpKRARepository(context);
            goalEmpRepository = new GoalEmpRepository(context);
            appraisalCycleRepository = new AppraisalCycleRepository(context);
            appraisalCycleModuleConfigRepository = new AppraisalCycleModuleConfigRepository(context);
            appraisalCycleEmployeeRepository = new AppraisalCycleEmployeeRepository(context);
            appraisalReviewerRepository = new AppraisalReviewerRepository(context);
            appraisalModuleScoreDetailRepository = new AppraisalModuleScoreDetailRepository(context);
            appraisalCycleDocumentRepository = new AppraisalCycleDocumentRepository(context);
            kRAvsGoalRepository = new KRAvsGoalRepository(context);
            projectappraisalRepository = new ProjectAppraisalRepository(context);
            projectcontributorRepository = new ProjectContributorRepository(context);
            formLabelRepository = new FormLabelRepository(context);
            preonboardingQuizRepository = new PreonboardingQuizRepository(context);
            competencyTemplatesRepository = new CompetencyTemplatesRepository(context);
            attendanceRecordRepository = new AttendanceRecordRepository(context);
            productionTemplatesRepository = new ProductionTemplatesRepository(context);
            disciplineTemplatesRepository = new DisciplineTemplatesRepository(context);
            empDisciplineRepository = new EmpDisciplineRepository(context);
            empCompetencyRepository = new EmpCompetencyRepository(context);
            leavesDevRepository = new LeavesDevRepository(context);
            empLeaveBalancesDevRepository = new EmpLeaveBalancesDevRepository(context);

            kpiEmpRepository = new KpiEmpRepository(context);
            employeeSkillRepository = new EmployeeSkillRepository(context);
            empProductionRecordRepository = new EmpProductionRecordRepository(context);
            reportTemplateRepository = new ReportTemplateRepository(context);
            reportPermissionRepository = new ReportPermissionRepository(context);
            reportArchiveRepository = new ReportArchiveRepository(context);
            appraisalDocumentModuleRepository = new AppraisalDocumentModuleRepository(context);
            appraisalEmployeeScoreRepository = new AppraisalEmployeeScoreRepository(context);
            appraisalEmployeeModuleScoreRepository = new AppraisalEmployeeModuleScoreRepository(context);
            appraisalReviewerScoreRepository = new AppraisalReviewerScoreRepository(context);
            performanceBoxSetupRepository = new PerformanceBoxSetupRepository(context);
            performanceBoxConfigRepository = new PerformanceBoxConfigRepository(context);
            //summaryTemplateRepository = new SummaryTemplateRepository(context);
            employeeSummaryRepository = new EmployeeSummaryRepository(context);
            feedbackRepository = new FeedbackRepository(context);
            maternityLeaveRespository = new MaternityLeaveRepository(context);

            festivalBonusRepository = new FestivalBonusRepository(context);
                        salaryImpactRepository = new SalaryImpactRepository(context);
                        SalaryIncrementTemplateRepository = new SalaryIncrementTemplateRepository(context);
                        SalaryIncrementTemplateRuleRepository = new SalaryIncrementTemplateRuleRepository(context);
                        SalaryIncrementTemplateAssignmentRepository = new SalaryIncrementTemplateAssignmentRepository(context);
                        earnedLeaveRepository = new EarnedLeaveRepository(context);
            earnedLeaveSettingsRepository = new EarnedLeaveSettingsRepository(context);
            holidayAllowanceRepository = new HolidayAllowanceRepository(context);
            casualSalaryRepository = new CasualSalaryRepository(context);
            salaryTaxRepository = new SalaryTaxRepository(context);
            manualSalaryRepository = new ManualSalaryRepository(context);
            advanceSalaryRepository = new AdvanceSalaryRepository(context);
            NeedToProcessRepository = new NeedToProcessRepository(context);
            ratingConfigsRepository = new RatingConfigsRepository(context);
            performanceDashboardRepository = new PerformanceDashboardRepository(context);
            comweekdaysRepository = new ComweekdaysRepository(context);

            pmsQuestionnaireTemplateRepository = new PmsQuestionnaireTemplateRepository(context);
            pmsQuestionnaireTemplateQuestionRepository = new PmsQuestionnaireTemplateQuestionRepository(context);
            pmsQuestionnaireTemplateAssignmentRepository = new PmsQuestionnaireTemplateAssignmentRepository(context);
            auditLogRepository = new AuditLogRepository(auditContext);
        }
        public async ValueTask DisposeAsync()
        {
            if (_DbContext != null)
            {
                await _DbContext.DisposeAsync();
            }
        }

        public virtual async Task SaveAsync(CancellationToken token)
        {
            await _DbContext.SaveChangesAsync(token);
        }
    }
}
