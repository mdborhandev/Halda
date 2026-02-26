
using Halda.Core.DTO;
using Halda.Core.Models.Attendance;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class ShiftRepository : BaseRepository<Shift, string>, IShiftRepository
    {
        public ShiftRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        // Function to get a list of shifts with pagination and search functionality
        public async Task<List<Shift>> GetShiftListAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5)
        {
            // Start with the base query for shifts
            var query = _dbContext.Shifts.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x => x.ShiftName.ToLower().Contains(searchTerm) ||
                                         x.ShiftType.ToLower().Contains(searchTerm));
            }

            // Filter by Company ID
            query = query.Where(x => x.CompanyId == companyId && x.IsDelete == false);

            // Get total record count
            int totalRecordCount = await query.CountAsync(token);

            // Paginate the results
            var shifts = await query
                .OrderBy(x => x.Serial)
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(token);

            return shifts;
        }

        // Function to get a list of shifts without pagination
        public async Task<List<Shift>> GetShiftList(string searchTerm, string companyId, CancellationToken token) // Mobile
        {
            // Start with the base query for shifts
            var query = _dbContext.Shifts.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x => x.ShiftName.ToLower().Contains(searchTerm) ||
                                         x.ShiftType.ToLower().Contains(searchTerm));
            }

            // Filter by Company ID
            query = query.Where(x => x.CompanyId == companyId);

            // Get total record count
            int totalRecordCount = await query.CountAsync(token);

            // Paginate the results
            var shifts = await query
                .OrderByDescending(x => x.Id)
                .ToListAsync(token);

            return shifts;
        }

        // Function to get the total record count of shifts based on search term and company ID
        public async Task<int> GetTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token)
        {
            // Start with the base query for shifts
            var query = _dbContext.Shifts.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(x => x.CompanyId == companyId &&
                                         (x.ShiftName.ToLower().Contains(searchTerm) ||
                                         x.ShiftType.ToLower().Contains(searchTerm)) &&
                                         x.IsDelete == false);
            }

            // Filter by Company ID
            return await query.CountAsync(token);
        }

        // Function to get all shifts with optional search term and company ID
        public async Task<List<object>> GetAllShifts(string searchTerm, string companyId, string selectedvalue, CancellationToken token)
        {
            // Base query: Filter by company and IsDelete, ordered by Serial
            var baseQuery = _dbContext.Shifts
                .Where(x => x.CompanyId == companyId && !x.IsDelete)
                .OrderBy(x => x.Serial)
                .AsQueryable();

            var resultList = new List<object>();

            if (string.IsNullOrEmpty(searchTerm))
            {
                // Take first 10 shifts ordered by Serial
                var firstTenShifts = await baseQuery
                    .Take(10)
                    .Select(s => new
                    {
                        Id = s.Id,
                        Text = $"{s.ShiftName} - [{s.ShiftIn:hh\\:mm tt} - {s.ShiftOut:hh\\:mm tt}] - {s.ShiftType}",
                        Value = s.ShiftName,
                        Selected = s.ShiftName == "N/A"
                    })
                    .ToListAsync(token);

                resultList.AddRange(firstTenShifts);
            }
            else
            {
                var lowerCaseSearchTerm = searchTerm.ToLower();

                var matchingShifts = await baseQuery
                    .Where(s =>
                        s.ShiftName.ToLower().Contains(lowerCaseSearchTerm) ||
                        s.Id.Contains(searchTerm))
                    .OrderBy(s => s.Serial)
                    .Select(s => new SelectListdto
                    {
                        Id = s.Id,
                        Text = $"{s.ShiftName} - [{s.ShiftIn:hh\\:mm tt} - {s.ShiftOut:hh\\:mm tt}] - {s.ShiftType}"
                    })
                    .ToListAsync(token);

                resultList.AddRange(matchingShifts);
            }

            // Ensure selected value is included if not already in the result
            if (!string.IsNullOrEmpty(selectedvalue) && !resultList.Any(x =>
                (x is SelectListdto dto && dto.Id == selectedvalue) ||
                (x.GetType().GetProperty("Id")?.GetValue(x)?.ToString() == selectedvalue)))
            {
                var selectedItem = await _dbContext.Shifts
                    .Where(s => s.Id == selectedvalue && s.CompanyId == companyId && !s.IsDelete)
                    .Select(s => new
                    {
                        Id = s.Id,
                        Text = $"{s.ShiftName} - [{s.ShiftIn:hh\\:mm tt} - {s.ShiftOut:hh\\:mm tt}] - {s.ShiftType}",
                        Value = s.ShiftName,
                        Selected = s.ShiftName == "N/A"
                    })
                    .FirstOrDefaultAsync(token);

                if (selectedItem != null)
                {
                    resultList.Insert(0, selectedItem);
                }
            }

            return resultList;
        }


        public async Task<string> GetOrCreateShiftIdAsync(string shiftName, string companyId, CancellationToken token)
        {
            // Validate and normalize the shift name for case-insensitive comparison
            if (string.IsNullOrWhiteSpace(shiftName))
            {
                throw new ArgumentException("Shift name cannot be null or empty.", nameof(shiftName));
            }
            string normalizedShiftName = shiftName.Trim().ToLowerInvariant();

            // Check if the shift already exists for the given company
            var existingShift = await _dbContext.Shifts
                .Where(d => d.ShiftName.ToLower() == normalizedShiftName && d.CompanyId == companyId)
                .FirstOrDefaultAsync(token);

            if (existingShift != null)
            {
                return existingShift.Id; // Return existing shift ID
            }

            // Create a new shift with demo/default values
            var newShift = new Shift
            {
                ShiftName = shiftName.Trim(), // Preserve original casing for display
                CompanyId = companyId,
                ShiftType = "G",
                ShiftIn = new TimeOnly(09, 00),
                ShiftOut = new TimeOnly(18, 00),
                ShiftLate = new TimeOnly(09, 00),
                Serial = 1,
                EarlyEntryMarginTime = new TimeOnly(00, 00),
                LateEntryMarginTime = new TimeOnly(00, 00),
                EarlyExitMarginTime = new TimeOnly(00, 00),
                LateExitMarginTime = new TimeOnly(00, 00),
                BreakDuration = new TimeOnly(00, 00),
                BreakIn = new TimeOnly(00, 00),
                BreakOut = new TimeOnly(00, 15),
                SecondBreakDuration = new TimeOnly(00, 00),
                SecondBreakIn = new TimeOnly(00, 00),
                SecondBreakOut = new TimeOnly(00, 00),
                ThirdBreakDuration = new TimeOnly(00, 00),
                ThirdBreakIn = new TimeOnly(00, 00),
                ThirdBreakOut = new TimeOnly(00, 15),
                NightCross = new TimeOnly(00, 00),
                WeekendAllowTime = new TimeOnly(00, 00),
                TotalHour = new TimeOnly(00, 00),
                Location = "Default Location",
                isActive = true
            };

            _dbContext.Shifts.Add(newShift);
            await _dbContext.SaveChangesAsync(token);

            return newShift.Id; // Return the newly created shift ID
        }


        // Function to get a list of shift types with optional search term
        public async Task<List<SelectListdto>> GetShiftTypesAsync(string searchTerm, CancellationToken token)
        {
            // Get the list of shift types from the variabledata table
            var query = _dbContext.VariableData.AsQueryable();

            query = query.Where(x => x.Type == "ShiftType");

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
                                 d.Value1.ToLower().Contains(lowerCaseSearchTerm) ||
                                 !string.IsNullOrEmpty(d.LocalName) ? d.LocalName.ToLower().Contains(lowerCaseSearchTerm) : false);
            }

            // Select the required fields and convert to a list of SelectListdto
            var result = await query.Select(d => new SelectListdto
            {
                Id = d.Value,
                Text = d.Value1 + " - " + d.LocalName,
                Serial = d.Order,
                Selected = d.Value == "G" ? true : false
            }).OrderBy(x => x.Serial)
                .ToListAsync(token);

            return result;
        }

        // Function to remove a shift by setting IsDelete to true (soft delete)
        public async Task SoftDeleteAsync(string shiftId)
        {
            // Soft delte the shift with the given ID
            var shift = await _dbContext.Shifts.FindAsync(shiftId);

            // Seach the shift ID in the Employee table to check if it is in use
            var isShiftInUse = await _dbContext.Employees.AnyAsync(e => e.ShiftId == shiftId && e.IsDelete == false);

            if (isShiftInUse)
            {
                throw new InvalidOperationException("Cannot delete shift because it is in use by one or more employees.");
            }
            else if (shift != null)
            {
                shift.IsDelete = true; // Set IsDelete to true for soft delete
                _dbContext.Shifts.Update(shift); // Update the entity in the context
                await _dbContext.SaveChangesAsync(); // Save changes to the database
            }
        }

        public async Task<int?> GetSLNo(string comid, CancellationToken token)
        {
            var maxval = await _dbContext.Shifts.Where(x => x.CompanyId == comid && x.IsDelete == false).MaxAsync(x => x.Serial, token);
            return maxval == null ? 1 : maxval + 1;

        }
    }
}