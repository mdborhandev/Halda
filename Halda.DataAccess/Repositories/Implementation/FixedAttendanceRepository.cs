using Halda.Core.DTO;
using Halda.Core.DTO.Attendance;
using Halda.Core.Models.Attendance;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

public class FixedAttendanceRepository : BaseRepository<FixedAttendance, string>, IFixedAttendanceRepository
{
    public FixedAttendanceRepository(HaldaDbContext dbContext) : base(dbContext)
    {

    }
    // Method to update or create a fixed attendance record
    public async Task UpdateFixedAttendance(FxAttendanceDTO fixedAttendance, CancellationToken token)
    {
        try
        {
            // Search for the entity to update.
            var entity = await _dbContext.FixedAttendances
                .SingleOrDefaultAsync(x => x.EmpId == fixedAttendance.Emp_Id &&
                                           x.PunchDate == fixedAttendance.Punch_Date.ToUniversalTime(), token);

            if (entity != null)
            {
                // Update existing entity.
                entity.Status = fixedAttendance.Status;
                entity.Remark = fixedAttendance.Remark;
                entity.OverTime = TimeSpan.Parse(fixedAttendance.OverTime);
                entity.TimeIn = TimeOnly.FromDateTime(DateTime.Today.Add(fixedAttendance.In_Time));
                entity.TimeOut = TimeOnly.FromDateTime(DateTime.Today.Add(fixedAttendance.Out_Time));
                entity.ShiftId = fixedAttendance.Shift_Id;
                entity.State = Halda.Core.Enums.Status.Approved;
                entity.DateUpdated = DateTime.UtcNow;
                entity.UpdateByUserId = fixedAttendance.UserId;

                _dbContext.Entry(entity).State = EntityState.Modified;
            }
            else
            {
                // Create a new entity.
                var newEntity = new FixedAttendance
                {
                    Id = Guid.NewGuid().ToString(),
                    EmpId = fixedAttendance.Emp_Id,
                    PunchDate = (DateTime)fixedAttendance.Punch_Date.ToUniversalTime(),
                    Status = fixedAttendance.Status,
                    Remark = fixedAttendance.Remark,
                    OverTime = TimeSpan.Parse(fixedAttendance.OverTime),
                    TimeIn = TimeOnly.FromDateTime(DateTime.Today.Add(fixedAttendance.In_Time)),
                    TimeOut = TimeOnly.FromDateTime(DateTime.Today.Add(fixedAttendance.Out_Time)),
                    ShiftId = fixedAttendance.Shift_Id,
                    CompanyId = fixedAttendance.ComId,
                    CreatedByUserId = fixedAttendance.UserId,
                    IsDelete = false,
                    State = Halda.Core.Enums.Status.Approved,
                    DateAdded = DateTime.UtcNow,
                };

                await _dbContext.FixedAttendances.AddAsync(newEntity, token);
            }
        }
        catch (Exception)
        {
            throw;
        }
    }
    // Method to set attendance app data
    public async Task SetAttendanceApp(RawDataUploadApp rawData)
    {
        try
        {
            if (rawData == null)
            {
                throw new Exception("RawData cannot be null.");
            }

            await _dbContext.RawDataUploadApp.AddAsync(rawData);

        }
        catch (Exception ex)
        {
            
            throw;
        }
    }
    // Method to get attendance statuses based on search term and company ID
    public async Task<List<SelectListdto>> GetAttendanceStatusesAsync(string searchTerm, string companyId, CancellationToken token)
    {
        // Get the list of attendance statuses from the variabledata table

        var query = _dbContext.VariableData.AsQueryable();

        query = query.Where(x => x.Type == "Attendance Status" && x.CompanyId == companyId);

        // Check if searchTerm is null or empty, if so load the first 10 departments
        if (string.IsNullOrEmpty(searchTerm))
        {
            // Convert the result of GetAll() to IQueryable
            query = query.Take(10);
        }
        else
        {
            var lowerCaseSearchTerm = searchTerm.ToLower();
            query = query.Where(d => //d.Type.ToLower().Contains(lowerCaseSearchTerm) ||
                             d.Value1.ToLower().Contains(lowerCaseSearchTerm));
        }

        var result = await query.Select(d => new SelectListdto
        {
            Id = d.Value,
            Text = d.Value1,
            Serial = d.Order,
            Selected = d.Value == "P"? true : false
        }).OrderBy(x => x.Serial)
            .ToListAsync(token);

        return result;
    }
}