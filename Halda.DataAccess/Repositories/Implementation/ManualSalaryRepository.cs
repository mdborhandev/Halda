using Dapper;
using Halda.Core.Models.Process;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class ManualSalaryRepository : BaseRepository<ManualSalary, string>, IManualSalaryRepository
    {
        public ManualSalaryRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<IEnumerable<ManualSalary>> GetManualSalariesByMonthYear(string companyId, int month, int year)
        {
            var query = from ms in _dbContext.ManualSalaries
                        join e in _dbContext.Employees on ms.EmpId equals e.Id
                        join eb in _dbContext.EmployeeBanks on e.Id equals eb.EmployeeId into bankGroup
                        from eb in bankGroup.DefaultIfEmpty()
                        where ms.CompanyId == companyId
                            && ms.Month == month
                            && ms.Year == year
                            && !ms.IsDelete
                            && (ms.IsVisible ?? true)
                        select new ManualSalary
                        {
                            Id = ms.Id,
                            CompanyId = ms.CompanyId,
                            CompanyName = ms.CompanyName,
                            EmpId = ms.EmpId,
                            EmployeeCode = ms.EmployeeCode,
                            Base = ms.Base,
                            Month = ms.Month,
                            Year = ms.Year,
                            WorkingDays = ms.WorkingDays,
                            EmpType = ms.EmpType,
                            DepartmentId = ms.DepartmentId,
                            Department = ms.Department,
                            DesignationId = ms.DesignationId,
                            Designation = ms.Designation,
                            SectionId = ms.SectionId,
                            Section = ms.Section,
                            LineId = ms.LineId,
                            Line = ms.Line,
                            FloorId = ms.FloorId,
                            Floor = ms.Floor,
                            ShiftId = ms.ShiftId,
                            Shift = ms.Shift,
                            SubSectionId = ms.SubSectionId,
                            SubSection = ms.SubSection,
                            PaySource = ms.PaySource,

                            // Earnings
                            Earn1 = ms.Earn1,
                            Earn2 = ms.Earn2,
                            Earn3 = ms.Earn3,
                            Earn4 = ms.Earn4,
                            Earn5 = ms.Earn5,
                            Earn6 = ms.Earn6,
                            Earn7 = ms.Earn7,
                            Earn8 = ms.Earn8,
                            Earn9 = ms.Earn9,
                            Earn10 = ms.Earn10,
                            Earn11 = ms.Earn11,
                            Earn12 = ms.Earn12,
                            Earn13 = ms.Earn13,
                            Earn14 = ms.Earn14,
                            Earn15 = ms.Earn15,
                            Earn16 = ms.Earn16,
                            Earn17 = ms.Earn17,
                            Earn18 = ms.Earn18,
                            Earn19 = ms.Earn19,
                            Earn20 = ms.Earn20,
                            Earn21 = ms.Earn21,
                            Earn22 = ms.Earn22,
                            Earn23 = ms.Earn23,
                            Earn24 = ms.Earn24,
                            Earn25 = ms.Earn25,
                            MaxEarning = ms.MaxEarning,

                            // Additions
                            Add1 = ms.Add1,
                            Add2 = ms.Add2,
                            Add3 = ms.Add3,
                            Add4 = ms.Add4,
                            Add5 = ms.Add5,
                            Add6 = ms.Add6,
                            Add7 = ms.Add7,
                            Add8 = ms.Add8,
                            Add9 = ms.Add9,
                            Add10 = ms.Add10,
                            Add11 = ms.Add11,
                            Add12 = ms.Add12,
                            Add13 = ms.Add13,
                            Add14 = ms.Add14,
                            Add15 = ms.Add15,
                            Add16 = ms.Add16,
                            Add17 = ms.Add17,
                            Add18 = ms.Add18,
                            Add19 = ms.Add19,
                            Add20 = ms.Add20,
                            Add21 = ms.Add21,
                            Add22 = ms.Add22,
                            Add23 = ms.Add23,
                            Add24 = ms.Add24,
                            Add25 = ms.Add25,

                            // Deductions
                            Ded1 = ms.Ded1,
                            Ded2 = ms.Ded2,
                            Ded3 = ms.Ded3,
                            Ded4 = ms.Ded4,
                            Ded5 = ms.Ded5,
                            Ded6 = ms.Ded6,
                            Ded7 = ms.Ded7,
                            Ded8 = ms.Ded8,
                            Ded9 = ms.Ded9,
                            Ded10 = ms.Ded10,
                            Ded11 = ms.Ded11,
                            Ded12 = ms.Ded12,
                            Ded13 = ms.Ded13,
                            Ded14 = ms.Ded14,
                            Ded15 = ms.Ded15,
                            Ded16 = ms.Ded16,
                            Ded17 = ms.Ded17,
                            Ded18 = ms.Ded18,
                            Ded19 = ms.Ded19,
                            Ded20 = ms.Ded20,
                            Ded21 = ms.Ded21,
                            Ded22 = ms.Ded22,
                            Ded23 = ms.Ded23,
                            Ded24 = ms.Ded24,
                            Ded25 = ms.Ded25,

                            // Attendance fields
                            Present = ms.Present,
                            Absent = ms.Absent,
                            Late = ms.Late,
                            TotalOTHours = ms.TotalOTHours,
                            TotalOTAmount = ms.TotalOTAmount,
                            AttendanceBonus = ms.AttendanceBonus,
                            Loan = ms.Loan,
                            LateDeduction = ms.LateDeduction,
                            AbsentDeduction = ms.AbsentDeduction,
                            TotalAddition = ms.TotalAddition,
                            TotalDeduction = ms.TotalDeduction,
                            NetPayable = ms.NetPayable
                        };

            return await query.ToListAsync();
        }
        public async Task ProcessManualSalaryAsync(
             string companyId,
             DateTime fromDate,
             DateTime toDate,
             string[] employeeIds,
             string editedRowsJson,
             CancellationToken cancellationToken = default)
                {
                    var parameters = new[]
                    {
                new NpgsqlParameter("p_company_id", companyId),
                new NpgsqlParameter("p_from_date", fromDate), // → timestamp with time zone
                new NpgsqlParameter("p_to_date", toDate),     // → timestamp with time zone
                new NpgsqlParameter("p_employee_ids", employeeIds), // auto-detect text[]
                new NpgsqlParameter("p_edited_rows", editedRowsJson) { NpgsqlDbType = NpgsqlDbType.Jsonb }
            };

                    await _dbContext.Database.ExecuteSqlRawAsync(
                        @"CALL process_manual_salary(
                      @p_company_id,
                      @p_from_date,
                      @p_to_date,
                      @p_employee_ids,
                      @p_edited_rows)",
                        parameters,
                        cancellationToken);
                }

    }

}