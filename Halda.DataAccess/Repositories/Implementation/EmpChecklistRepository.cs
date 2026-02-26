using Halda.Core.DTO.Onboarding;
using Halda.Core.Enums;
using Halda.Core.Models.Onboarding;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class EmpChecklistRepository : BaseRepository<EmployeeChecklist, string>, IEmpChecklistRepository
    {
        public EmpChecklistRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        public async Task<EmployeeChecklistGroupedViewModel> GetEmployeeChecklistAsync(
     string employeeId,
     string comid,
     string userid,
     CancellationToken token)
        {
            // Get designationId from employee
            var designationId = await _dbContext.Employees
                .Where(e => e.Id == employeeId && e.CompanyId == comid)
                .Select(e => e.DesignationId)
                .FirstOrDefaultAsync(token);

            if (string.IsNullOrEmpty(designationId))
            {
                return new EmployeeChecklistGroupedViewModel(); // Employee not found or no designation
            }

            // Check if there are any existing tasks for the employee
            var existingTasks = await _dbContext.EmployeeChecklists
                .AnyAsync(x => x.CompanyId == comid && x.EmployeeId == employeeId, token);

            if (!existingTasks)
            {
                // If no existing tasks, create new checklists from the template
                var checklistAdmins = await _dbContext.EmployeeChecklistAdmins
                    .Where(x => x.DesignationId == designationId && x.CompanyId == comid)
                    .ToListAsync(token);

                var newChecklists = checklistAdmins
                    .Select(admin => new EmployeeChecklist
                    {
                        EmployeeId = employeeId,
                        Task = admin.Task.Trim(),
                        CompanyId = comid,
                        Serial = admin.Serial,
                        CreatedByUserId = userid,
                        DateAdded = DateTime.UtcNow,
                        DateUpdated = DateTime.UtcNow,
                        Title = admin.Title,
                        Notes = admin.Notes,
                        InDays = admin.InDays,
                        PointofContact = admin.PointofContact,
                        PocEmail = admin.PocEmail,
                        Status = Status.Pending,
                        IsDelete = false
                    }).ToList();

                await _dbContext.EmployeeChecklists.AddRangeAsync(newChecklists, token);
                await _dbContext.SaveChangesAsync(token);
            }

            // Fetch the employee checklists with grouping similar to designation
            var query = from checklist in _dbContext.EmployeeChecklists
                        join employee in _dbContext.Employees
                            on checklist.EmployeeId equals employee.Id
                        join pocEmployee in _dbContext.Employees
                            on checklist.PointofContact equals pocEmployee.Id into pocJoin
                        from poc in pocJoin.DefaultIfEmpty()
                        where checklist.EmployeeId == employeeId && checklist.CompanyId == comid && !checklist.IsDelete
                        select new
                        {
                            checklist,
                            Employee = employee,
                            PocEmployee = poc
                        };

            var employeeData = await query
                .GroupBy(x => x.Employee)
                .Select(employeeGroup => new EmployeeChecklistGroupedViewModel
                {
                    EmployeeId = employeeGroup.Key.Id,
                    EmployeeName = $"{employeeGroup.Key.EmployeeCode} {employeeGroup.Key.FirstName} {employeeGroup.Key.LastName}",
                    Titles = employeeGroup
                        .GroupBy(x => new { x.checklist.Title, x.checklist.InDays })
                        .Select(titleGroup => new TitleEmployeeChecklistViewModel
                        {
                            Title = titleGroup.Key.Title,
                            InDays = titleGroup.Key.InDays,
                            Tasks = titleGroup.Select(x => new EmployeeChecklistViewModel
                            {
                                Id = x.checklist.Id,
                                EmployeeId = x.checklist.PointofContact,
                                Title = x.checklist.Title,
                                Task = x.checklist.Task,
                                Notes = x.checklist.Notes,
                                PointofContact = x.PocEmployee != null
                                    ? $"{x.PocEmployee.EmployeeCode} {x.PocEmployee.FirstName} {x.PocEmployee.LastName}"
                                    : x.checklist.PointofContact,
                                PocEmail = x.checklist.PocEmail,
                                InDays = x.checklist.InDays,
                                Status = x.checklist.Status,
                                StartDate = x.checklist.StartDate,
                                EndDate = x.checklist.EndDate,
                                IsDone = x.checklist.Status == Status.Completed
                            }).ToList()
                        }).ToList()
                })
                .FirstOrDefaultAsync(token);

            return employeeData ?? new EmployeeChecklistGroupedViewModel();
        }


        public async Task<EmployeeChecklistGroupedViewModel> ReassignEmployeeChecklistAsync(
    string employeeId,
    string newDesignationId,
    string comid,
    string userid,
    CancellationToken token)
        {
            // 1. Delete the existing checklists for the employee
            var existingChecklists = await _dbContext.EmployeeChecklists
                .Where(x => x.CompanyId == comid && x.EmployeeId == employeeId)
                .ToListAsync(token);

            if (existingChecklists.Any())
            {
                _dbContext.EmployeeChecklists.RemoveRange(existingChecklists);
                await _dbContext.SaveChangesAsync(token);
            }

            // 2. Assign new checklists from the new designation
            var checklistAdmins = await _dbContext.EmployeeChecklistAdmins
                .Where(x => x.DesignationId == newDesignationId && x.CompanyId == comid)
                .ToListAsync(token);

            var newChecklists = checklistAdmins.Select(admin => new EmployeeChecklist
            {
                EmployeeId = employeeId,
                Task = admin.Task.Trim(),
                CompanyId = comid,
                Serial = admin.Serial,
                CreatedByUserId = userid,
                DateAdded = DateTime.UtcNow,
                DateUpdated = DateTime.UtcNow,
                Title = admin.Title,
                Notes = admin.Notes,
                InDays = admin.InDays,
                PointofContact = admin.PointofContact,
                PocEmail = admin.PocEmail,
                Status = Status.Pending,
                IsDelete = false
            }).ToList();

            if (newChecklists.Any())
            {
                await _dbContext.EmployeeChecklists.AddRangeAsync(newChecklists, token);
                await _dbContext.SaveChangesAsync(token);
            }

            // 3. Fetch updated employee checklists using same query as GetEmployeeChecklistAsync
            var query = from checklist in _dbContext.EmployeeChecklists
                        join employee in _dbContext.Employees
                            on checklist.EmployeeId equals employee.Id
                        join pocEmployee in _dbContext.Employees
                            on checklist.PointofContact equals pocEmployee.Id into pocJoin
                        from poc in pocJoin.DefaultIfEmpty()
                        where checklist.EmployeeId == employeeId && checklist.CompanyId == comid && !checklist.IsDelete
                        select new
                        {
                            checklist,
                            Employee = employee,
                            PocEmployee = poc
                        };

            var employeeData = await query
                .GroupBy(x => x.Employee)
                .Select(employeeGroup => new EmployeeChecklistGroupedViewModel
                {
                    EmployeeId = employeeGroup.Key.Id,
                    EmployeeName = $"{employeeGroup.Key.EmployeeCode} {employeeGroup.Key.FirstName} {employeeGroup.Key.LastName}",
                    Titles = employeeGroup
                        .GroupBy(x => new { x.checklist.Title, x.checklist.InDays })
                        .Select(titleGroup => new TitleEmployeeChecklistViewModel
                        {
                            Title = titleGroup.Key.Title,
                            InDays = titleGroup.Key.InDays,
                            Tasks = titleGroup.Select(x => new EmployeeChecklistViewModel
                            {
                                Id = x.checklist.Id,
                                EmployeeId = x.checklist.PointofContact,
                                Title = x.checklist.Title,
                                Task = x.checklist.Task,
                                Notes = x.checklist.Notes,
                                PointofContact = x.PocEmployee != null
                                    ? $"{x.PocEmployee.EmployeeCode} {x.PocEmployee.FirstName} {x.PocEmployee.LastName}"
                                    : x.checklist.PointofContact,
                                PocEmail = x.checklist.PocEmail,
                                InDays = x.checklist.InDays,
                                Status = x.checklist.Status,
                                StartDate = x.checklist.StartDate,
                                EndDate = x.checklist.EndDate,
                                IsDone = x.checklist.Status == Status.Completed
                            }).ToList()
                        }).ToList()
                })
                .FirstOrDefaultAsync(token);

            return employeeData ?? new EmployeeChecklistGroupedViewModel();
        }


    }
}
