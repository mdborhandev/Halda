using Halda.Core.DTO.LearningAdmin;
using Halda.Core.Enums;
using Halda.Core.Models.Learning;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class EmployeeCourseRepository : BaseRepository<EmployeeCourse, string>, IEmployeeCourseRepository
    {
        public EmployeeCourseRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<bool> EmployeeCourseIfNotExists(string courseId ,string employeeId)
        {
            // Check if EmployeeCourse with the same Employee_id and Course_id already exists
            var existingCourse = await _dbContext.Set<EmployeeCourse>()
                                                  .Where(ec => ec.Employee_id == employeeId && ec.Course_id == courseId)
                                                  .FirstOrDefaultAsync();

            if (existingCourse != null)
            {
                // If the course already exists, return false to indicate no insert was made
                return false;
            }

            return true;
        }

        public async Task<EmployeeCourse> GetEmployeeCourseAsync(string courseId, string employeeId)
        {
            return await _dbContext.EmployeeCourse
                .FirstOrDefaultAsync(ec => ec.Course_id == courseId && ec.Employee_id == employeeId);
        }


        public async Task UpdateStatusAsync(string courseId, string employeeId, float result, string status)
        {
            var employeeCourse = await GetEmployeeCourseAsync(courseId, employeeId);
            if (employeeCourse != null)
            {
                if (employeeCourse.Status == "Completed")
                {
                    employeeCourse.Status = "Completed";
                }
                else
                {
                    employeeCourse.Status = status;
                }
                    
                employeeCourse.Final_assessment_result = result;
                _dbContext.EmployeeCourse.Update(employeeCourse);
                await _dbContext.SaveChangesAsync();
            }
        }

        public async Task UpdateStatustoCompleteandApprovedAsync( string employeecourseId, string status)
        {
            var employeeCourse = await _dbContext.EmployeeCourse
    .Where(ec => ec.Id == employeecourseId)
    .FirstOrDefaultAsync();
            if (employeeCourse != null)
            {
                if (employeeCourse.Status == "Completed")
                {
                    employeeCourse.Status = "Completed";
                }
                else
                {
                    employeeCourse.Status = status;
                }
                employeeCourse.Request_status = "Course Approved";
                _dbContext.EmployeeCourse.Update(employeeCourse);
                await _dbContext.SaveChangesAsync();
            }
        }


        //Khaled From Here

        public async Task<IEnumerable<object>> GetEmployeeCoursesByRequestStatusAsync(string[] statuses, string comid, string searchQuery = "")
        {
            if (statuses == null || statuses.Length == 0 || string.IsNullOrEmpty(comid))
            {
                return new List<object>();
            }

            if (_dbContext == null || _dbContext.EmployeeCourse == null || _dbContext.Course == null || _dbContext.Employees == null || _dbContext.Designations == null)
            {
                throw new Exception("Database context is not initialized.");
            }

            var coursesList = await _dbContext.Course
                .Where(c => c.requested == true && c.CompanyId == comid && !c.IsDelete)
                .Join(_dbContext.EmployeeCourse,
                    c => c.Id,
                    ec => ec.Course_id,
                    (c, ec) => new { Course = c, EmployeeCourse = ec, Courseid = ec.Course_id, Employeeid = ec.Employee_id, RequestStatus = ec.Request_status, Remark = ec.Remark })
                .Join(_dbContext.Employees,
                    ce => ce.EmployeeCourse.Employee_id,
                    e => e.Id,
                    (ce, e) => new { ce.Course, ce.EmployeeCourse, Employee = e, ce.Courseid, ce.Employeeid, ce.RequestStatus, ce.Remark })
                .Where(x=>x.Employee.IsActive==true)
                .Join(_dbContext.Designations,
                    ee => ee.Employee.DesignationId,
                    d => d.Id,
                    (ee, d) => new
                    {
                        Courseid = ee.Courseid,
                        Employeeid = ee.Employeeid,
                        CourseTitle = ee.Course.Title ?? "N/A",
                        Purpose = ee.Course.Purpose ?? "N/A",
                        Duration = ee.Course.Duration,
                        Duration_unit = ee.Course.Duration_unit,
                        Orgname = ee.Course.Orgname ?? "N/A",
                        Link = ee.Course.Link,
                        Fee = ee.Course.Fee,
                        EmployeeName = (!string.IsNullOrEmpty(ee.Employee.FirstName) && !string.IsNullOrEmpty(ee.Employee.LastName))
                            ? $"{ee.Employee.FirstName} {ee.Employee.LastName}"
                            : "Unknown",
                        PhotoPath = ee.Employee.PhotoPath ?? "N/A",
                        DepartmentId = ee.Employee.DepartmentId ?? "N/A",
                        DepartmentName=ee.Employee.Department.DeptName ?? "N/A",
                        DesigName = d.DesigName ?? "N/A",
                        RequestStatus = ee.RequestStatus ?? "Pending",
                        Remark = ee.Remark ?? "No Remark" ,
                        currency= ee.Course.currency?? "USD",
                        EmpCode=ee.Employee.EmployeeCode
                    })
                .ToListAsync(); // ✅ Convert to List before applying search filter

            // **Apply Search Filtering in Memory**
            if (!string.IsNullOrEmpty(searchQuery))
            {
                var searchTerms = searchQuery.Split(',').Select(s => s.Trim().ToLower()).ToList();

                coursesList = coursesList.Where(c =>
                    searchTerms.Any(term =>
                        (!string.IsNullOrEmpty(c.CourseTitle) && c.CourseTitle.ToLower().Contains(term)) ||
                        (!string.IsNullOrEmpty(c.Purpose) && c.Purpose.ToLower().Contains(term)) ||
                        (!string.IsNullOrEmpty(c.EmployeeName) && c.EmployeeName.ToLower().Contains(term)) ||
                        (!string.IsNullOrEmpty(c.Orgname) && c.Orgname.ToLower().Contains(term))
                    )
                ).ToList();
            }

            return coursesList.Any() ? coursesList : new List<object>();
        }

        public async Task<IEnumerable<object>> GetEmployeeCoursesByRequestStatusAsyncUser(string[] statuses, string comid, string employeeId, string searchQuery = "")
        {
            if (statuses == null || statuses.Length == 0 || string.IsNullOrEmpty(comid))
            {
                return new List<object>();
            }

            if (_dbContext == null || _dbContext.EmployeeCourse == null || _dbContext.Course == null || _dbContext.Employees == null || _dbContext.Designations == null)
            {
                throw new Exception("Database context is not initialized.");
            }

            var coursesList = await _dbContext.Course
                .Where(c => c.requested == true && c.CompanyId == comid && !c.IsDelete)
                .Join(_dbContext.EmployeeCourse,
                    c => c.Id,
                    ec => ec.Course_id,
                    (c, ec) => new { Course = c, EmployeeCourse = ec, Courseid = ec.Course_id, Employeeid = ec.Employee_id, RequestStatus = ec.Request_status, Remark = ec.Remark })
                .Join(_dbContext.Employees,
                    ce => ce.EmployeeCourse.Employee_id,
                    e => e.Id,
                    (ce, e) => new { ce.Course, ce.EmployeeCourse, Employee = e, ce.Courseid, ce.Employeeid, ce.RequestStatus, ce.Remark })
                .Where(x => x.Employee.IsActive == true && x.Employee.Id == employeeId)
                .Join(_dbContext.Designations,
                    ee => ee.Employee.DesignationId,
                    d => d.Id,
                    (ee, d) => new
                    {
                        Courseid = ee.Courseid,
                        Employeeid = ee.Employeeid,
                        CourseTitle = ee.Course.Title ?? "N/A",
                        Purpose = ee.Course.Purpose ?? "N/A",
                        Duration = ee.Course.Duration,
                        Duration_unit = ee.Course.Duration_unit,
                        Orgname = ee.Course.Orgname ?? "N/A",
                        Link = ee.Course.Link,
                        Fee = ee.Course.Fee,
                        EmployeeName = (!string.IsNullOrEmpty(ee.Employee.FirstName) && !string.IsNullOrEmpty(ee.Employee.LastName))
                            ? $"{ee.Employee.FirstName} {ee.Employee.LastName}"
                            : "Unknown",
                        PhotoPath = ee.Employee.PhotoPath ?? "N/A",
                        DepartmentId = ee.Employee.DepartmentId ?? "N/A",
                        DepartmentName = ee.Employee.Department.DeptName ?? "N/A",
                        DesigName = d.DesigName ?? "N/A",
                        RequestStatus = ee.RequestStatus ?? "Pending",
                        Remark = ee.Remark ?? "No Remark",
                        currency = ee.Course.currency ?? "USD",
                        EmpCode = ee.Employee.EmployeeCode
                    })
                .ToListAsync(); // ✅ Convert to List before applying search filter

            // **Apply Search Filtering in Memory**
            if (!string.IsNullOrEmpty(searchQuery))
            {
                var searchTerms = searchQuery.Split(',').Select(s => s.Trim().ToLower()).ToList();

                coursesList = coursesList.Where(c =>
                    searchTerms.Any(term =>
                        (!string.IsNullOrEmpty(c.CourseTitle) && c.CourseTitle.ToLower().Contains(term)) ||
                        (!string.IsNullOrEmpty(c.Purpose) && c.Purpose.ToLower().Contains(term)) ||
                        (!string.IsNullOrEmpty(c.EmployeeName) && c.EmployeeName.ToLower().Contains(term)) ||
                        (!string.IsNullOrEmpty(c.Orgname) && c.Orgname.ToLower().Contains(term))
                    )
                ).ToList();
            }

            return coursesList.Any() ? coursesList : new List<object>();
        }






        public async Task<(int EnrolledCount, int OngoingCount, int CompletedCount)> GetCourseStatusCountsAsync(string employeeId)
        {
            if (string.IsNullOrEmpty(employeeId))
            {
                throw new ArgumentException("Employee ID cannot be null or empty.", nameof(employeeId));
            }

            if (_dbContext == null || _dbContext.EmployeeCourse == null)
            {
                throw new InvalidOperationException("Database context is not initialized.");
            }

            var statusCounts = await _dbContext.EmployeeCourse
                .Where(ec => ec.Employee_id == employeeId && !string.IsNullOrEmpty(ec.Status)) // Ignore NULL/empty status
                .GroupBy(ec => ec.Status)
                .Select(g => new
                {
                    Status = g.Key,
                    Count = g.Count()
                })
                .ToListAsync();

            int enrolledCount = statusCounts.FirstOrDefault(x => x.Status == "Enrolled")?.Count ?? 0;
            int ongoingCount = statusCounts.FirstOrDefault(x => x.Status == "Ongoing")?.Count ?? 0;
            int completedCount = statusCounts.FirstOrDefault(x => x.Status == "Completed")?.Count ?? 0;

            return (enrolledCount, ongoingCount, completedCount);
        }


        //public async Task<IEnumerable<EmployeeCourse>> GetEmployeeCoursesByStatusAsync(string[] statuses, string comid)
        //{
        //    return await _dbContext.Set<EmployeeCourse>()
        //        .Where(ec => statuses.Contains(ec.Status) && ec.Em.CompanyId == comid)
        //        .Include(ec => ec.Course) // Load Course details
        //        .Include(ec => ec.Employee) // Load Employee details
        //        .ThenInclude(e => e.Designation) // Load Designation details
        //        .ToListAsync();
        //}

        public async Task<bool> UpdateCourseRequestStatusAsync(string cid, string eid, string newStatus, string Remark)
        {
            var employeeCourse = await _dbContext.EmployeeCourse
                .Where(ec => ec.Course_id == cid && ec.Employee_id == eid)
                .Select(ec => new
                {
                    ec.Course_id,
                    ec.Employee_id,
                    Request_status = ec.Request_status,
                    Certificate_file = ec.Certificate_file // Keep it nullable in anonymous type
                })
                .FirstOrDefaultAsync();

            if (employeeCourse == null)
            {
                return false; // No matching record found
            }

            // Only fetch the entity when it's confirmed available, avoiding NULL handling errors
            var entityToUpdate = await _dbContext.EmployeeCourse
                .FirstOrDefaultAsync(ec => ec.Course_id == cid && ec.Employee_id == eid);

            if (entityToUpdate == null)
            {
                return false;
            }

            // ✅ Update status without interacting with certificate_file
            entityToUpdate.Request_status = newStatus;
            entityToUpdate.Remark = Remark;

            await _dbContext.SaveChangesAsync();
            return true;
        }

        //public async Task<(List<EmployeeCourse> EmployeeCourses, List<Course> Courses)> GetEmployeeCoursesWithDetailsAsync(string employeeId, string status)
        //{
        //    var employeeCourses = await _dbContext.EmployeeCourse
        //        .Where(ec => ec.Employee_id == employeeId && ec.Status == status)
        //        .ToListAsync();

        //    if (!employeeCourses.Any())
        //        return (new List<EmployeeCourse>(), new List<Course>());

        //    var courseIds = employeeCourses.Select(ec => ec.Course_id).Distinct().ToList();

        //    var courses = await _dbContext.Course
        //        .Where(c => courseIds.Contains(c.Id))
        //        .ToListAsync();

        //    return (employeeCourses, courses);
        //}

        public async Task<int> CountByStatusAsync(string courseIds, string status)
        {
            return await _dbContext.Set<EmployeeCourse>()
                .Where(ec => courseIds.Contains(ec.Course_id)
                             && ec.Status == status
                             && !ec.IsDelete) // Only include records that are not deleted
                .Select(et => et.Id)
                .Distinct()
                .CountAsync();
        }

        public async Task<object> GetEmployeeCoursesWithDetailsAsync(string employeeId, string status)
        {
            var employeeCourses = await _dbContext.EmployeeCourse
                .Where(ec => ec.Employee_id == employeeId && ec.Status == status)
                .ToListAsync();

            if (!employeeCourses.Any())
                return new { Message = "No courses found.", EmployeeCourses = new List<object>() };

            var courseIds = employeeCourses.Select(ec => ec.Course_id).Distinct().ToList();

            var courses = await _dbContext.Course
                .Where(c => courseIds.Contains(c.Id))
                .ToListAsync();

            // Create an object response where each EmployeeCourse is mapped with its corresponding Course
            var result = new
            {
                EmployeeId = employeeId,
                Status = status,
                EmployeeCourses = employeeCourses.Select(ec => new
                {
                    ec.Guid,
                    ec.Employee_id,
                    ec.Course_id,
                    ec.Progress,
                    ec.Certificate_file,
                    ec.Final_assessment_result,
                    ec.Rating,
                    ec.Review,
                    ec.Profile_link,
                    ec.Completion_Date,
                    ec.Request_status,
                    ec.Status,
                    Course = courses.FirstOrDefault(c => c.Id == ec.Course_id) // Include Course Details
                }).ToList()
            };

            return result;
        }


        public void Update(EmployeeCourse employeeCourse)
        {
            _dbContext.EmployeeCourse.Update(employeeCourse);
        }


        public async Task<EmployeeCourse> GetByEmployeeAndCourseAsync(string employeeId, string courseId, CancellationToken cancellationToken)
        {
            return await _dbContext.EmployeeCourse
                .FirstOrDefaultAsync(ec => ec.Employee_id == employeeId && ec.Course_id == courseId, cancellationToken);
        }

        public void Delete(EmployeeCourse employeeCourse)
        {
            _dbContext.EmployeeCourse.Remove(employeeCourse);
        }


        public async Task<List<object>> GetEmployeeCourseDetailsAsync(string companyId)
        {
            var employeeCourses = await _dbContext.EmployeeCourse
                                       .Where(ec => ec.CompanyId == companyId && ec.IsDelete == false)
                                       .ToListAsync();

            var employeeIds = employeeCourses.Select(ec => ec.Employee_id).Distinct().ToList();
            var employees = await _dbContext.Employees
                                            .Where(e => employeeIds.Contains(e.Id) && e.IsDelete == false && e.IsActive)
                                            .ToListAsync();

            var courseIds = employeeCourses.Select(ec => ec.Course_id).Distinct().ToList();
            var courses = await _dbContext.Course
                                          .Where(c => courseIds.Contains(c.Id) && c.IsDelete == false)
                                          .ToListAsync();

            var designationIds = employees.Select(e => e.DesignationId).Distinct().ToList();
            var designations = await _dbContext.Designations
                                               .Where(d => designationIds.Contains(d.Id) && d.IsDelete == false)
                                               .ToListAsync();
            var departmentIds = employees.Select(e => e.DepartmentId).Distinct().ToList();
            var department = await _dbContext.Departments
                                                .Where(d => departmentIds.Contains(d.Id))
                                                .ToListAsync();

            var result = employeeCourses.Select(ec => (object)new
            {
                EmployeeCourse = ec,
                Employee = employees.FirstOrDefault(e => e.Id == ec.Employee_id),
                EmployeeCode=employees.FirstOrDefault(e => e.Id == ec.Employee_id)?.EmployeeCode,
                Course = courses.FirstOrDefault(c => c.Id == ec.Course_id),
                Designation = designations.FirstOrDefault(d =>
                    d.Id == employees.FirstOrDefault(e => e.Id == ec.Employee_id)?.DesignationId)?.DesigName,
                Department=department.FirstOrDefault(e=>e.Id==employees.FirstOrDefault(e=>e.Id==ec.Employee_id)?.DepartmentId)?.DeptName
            }).ToList();

            return result;
        }


        public async Task<CourseApprovalDetails> GetEmployeeCourseDetailsForApprovalAsync(string id, CancellationToken cancellationToken)
        {
            var employeeCourse = await _dbContext.EmployeeCourse
                .FirstOrDefaultAsync(ec => ec.Id == id && !ec.IsDelete && ec.Status == "Ongoing");

            if (employeeCourse == null)
                return null;

            var employee = await _dbContext.Employees
                .FirstOrDefaultAsync(e => e.Id == employeeCourse.Employee_id && !e.IsDelete);

            var course = await _dbContext.Course
                .FirstOrDefaultAsync(c => c.Id == employeeCourse.Course_id && !c.IsDelete);

            var designation = employee != null
                ? await _dbContext.Designations
                    .Where(d => d.Id == employee.DesignationId && !d.IsDelete)
                    .Select(d => d.DesigName)
                    .FirstOrDefaultAsync()
                : null;

            return new CourseApprovalDetails
            {
                EmployeeCourse = employeeCourse,
                Employee = employee,
                Course = course,
                Designation = designation
            };
        }


        public async Task<List<object>> GetEmployeeCourseDetailsCompleteAsync(string companyId)
        {
            var employeeCourses = await _dbContext.EmployeeCourse
    .Where(ec => ec.Status == "Completed" && ec.CompanyId == companyId && !ec.IsDelete)
    .ToListAsync();

            var employeeIds = employeeCourses.Select(ec => ec.Employee_id).Distinct().ToList();
            var employees = await _dbContext.Employees
                                            .Where(e => employeeIds.Contains(e.Id) && e.IsActive)
                                            .ToListAsync();

            var courseIds = employeeCourses.Select(ec => ec.Course_id).Distinct().ToList();
            var courses = await _dbContext.Course
                                          .Where(c => courseIds.Contains(c.Id))
                                          .ToListAsync();

            var designationIds = employees.Select(e => e.DesignationId).Distinct().ToList();
            var designations = await _dbContext.Designations
                                               .Where(d => designationIds.Contains(d.Id))
                                               .ToListAsync();
            var departmentIds = employees.Select(e => e.DepartmentId).Distinct().ToList();
            var department = await _dbContext.Departments
                                                .Where(d => departmentIds.Contains(d.Id))
                                                .ToListAsync();

            var result = employeeCourses.Select(ec => (object)new
            {
                EmployeeCourse = ec,
                Employee = employees.FirstOrDefault(e => e.Id == ec.Employee_id),
                EmployeeCode = employees.FirstOrDefault(e => e.Id == ec.Employee_id)?.EmployeeCode,
                Course = courses.FirstOrDefault(c => c.Id == ec.Course_id),
                Department = department.FirstOrDefault(e => e.Id == employees.FirstOrDefault(e => e.Id == ec.Employee_id)?.DepartmentId)?.DeptName,
                Designation = designations.FirstOrDefault(d =>
                    d.Id == employees.FirstOrDefault(e => e.Id == ec.Employee_id)?.DesignationId)?.DesigName
            }).ToList();

            return result;
        }
        public bool IsEmployeeEnrolledInCourse(string eid, string cid)
        {
            return _dbContext.EmployeeCourse
                .Any(ec => ec.Employee_id == eid && ec.Course_id == cid);
        }

        public async Task<IEnumerable<EmployeeCourse>> GetEmployeeCoursesByStatusAsync(string[] statuses, string companyId)
        {
            return await _dbContext.EmployeeCourse
                .Where(ec => statuses.Contains(ec.Status) && ec.CompanyId == companyId && !ec.IsDelete)
                .ToListAsync();
        }

        public async Task<IEnumerable<EmployeeCourse>> GetEmployeeCoursesByStatusAsync(string companyId)
        {
            return await _dbContext.EmployeeCourse
                .Where(ec => ec.CompanyId == companyId && !ec.IsDelete)
                .ToListAsync();
        }



        public async Task<bool> DeleteEmployeeCourseAsync(string employeeId, string courseId)
        {
            // Retrieve the employee-course record.
            var employeeCourse = await _dbContext.EmployeeCourse
                .FirstOrDefaultAsync(ec => ec.Employee_id == employeeId && ec.Course_id == courseId);

            var course = await _dbContext.Course.FirstOrDefaultAsync(c => c.Id == employeeCourse.Course_id);

            if (employeeCourse == null)
            {
                return false;
            }

            // Retrieve all modules for the given course.
            var modules = await _dbContext.Set<CourseModule>()
                                .Where(m => m.Course_id == courseId)
                                .ToListAsync();

            // For each module, get all material IDs and accumulate them.
            var materialIds = new List<string>();
            foreach (var module in modules)
            {
                var moduleMaterialIds = await _dbContext.Set<CourseMaterial>()
                                                .Where(cm => cm.Module_id == module.Id)
                                                .Select(cm => cm.Id)
                                                .ToListAsync();
                materialIds.AddRange(moduleMaterialIds);
            }
            // Ensure we have distinct material IDs.
            materialIds = materialIds.Distinct().ToList();

            // Find all EmployeeCourseMaterial records for the employee that are linked to any of these material IDs.
            var employeeCourseMaterials = await _dbContext.employeeCourseMaterials
                .Where(ecm => ecm.Employee_id == employeeId && materialIds.Contains(ecm.Material_id))
                .ToListAsync();

            // Remove associated EmployeeCourseMaterial records if any.
            if (employeeCourseMaterials.Any())
            {
                //_dbContext.employeeCourseMaterials.RemoveRange(employeeCourseMaterials);
                foreach (var ecm in employeeCourseMaterials)
                {
                    ecm.IsDelete = true;
                }
            }

            // Remove the EmployeeCourse record.
            //_dbContext.EmployeeCourse.Remove(employeeCourse);
            employeeCourse.IsDelete = true;
            course.IsDelete = true;

            // Commit all changes in a single transaction.
            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<double> CalculateAndSaveCourseProgress(string courseId, string employeeId)
        {
            // Retrieve all module IDs for the specified course.
            var moduleIds = await _dbContext.CourseModule
                .Where(cm => cm.Course_id == courseId)
                .Select(cm => cm.Id)
                .ToListAsync();

            // If no modules exist, set progress to 0.
            if (moduleIds == null || moduleIds.Count == 0)
                return 0;

            int totalModules = moduleIds.Count;
            int completedModules = 0;

            // Iterate through each module.
            foreach (var moduleId in moduleIds)
            {
                // Get all material IDs for the current module.
                var materialIds = await _dbContext.courseMaterials
                    .Where(m => m.Module_id == moduleId)
                    .Select(m => m.Id)
                    .ToListAsync();

                // If no materials exist for this module, treat it as incomplete.
                if (!materialIds.Any())
                    continue;

                bool moduleCompleted = true;

                // Check if all materials in the module have Status == true for this employee.
                foreach (var materialId in materialIds)
                {
                    bool allCompleted = await _dbContext.employeeCourseMaterials
                        .Where(e => e.Material_id == materialId && e.Employee_id == employeeId)
                        .AllAsync(e => e.Status == true);

                    if (!allCompleted)
                    {
                        moduleCompleted = false;
                        break;
                    }
                }

                if (moduleCompleted)
                    completedModules++;
            }

            // Calculate the progress percentage (completed modules / total modules * 100)
            double progress = ((double)completedModules / totalModules) * 100;
            progress = Math.Round(progress, 2);

            // Retrieve or create the EmployeeCourseProgress record.
            var employeeCourseProgress = await _dbContext.EmployeeCourse
                .FirstOrDefaultAsync(e => e.Course_id == courseId && e.Employee_id == employeeId);

            if (employeeCourseProgress != null)
            {
                employeeCourseProgress.Progress = (decimal)progress;
            }
            else
            {
                employeeCourseProgress = new EmployeeCourse
                {
                    Progress = (decimal)progress
                };
                await _dbContext.EmployeeCourse.AddAsync(employeeCourseProgress);
            }

            // Save changes to the database.
            await _dbContext.SaveChangesAsync();

            return progress;
        }


        public async Task<List<EmployeeCourse>> GetEmployeeIdsByCourseIdAsync(string courseId)
        {
            var employeeIds = await _dbContext.EmployeeCourse
                .Where(ec => ec.Course_id == courseId).ToListAsync();

            return employeeIds; // Returns a list of Employee_id as strings
        }


        public async Task UpdateRemarkAsync(EmployeeCourse updatedEmployeeCourse, CancellationToken cancellationToken)
        {
            if (updatedEmployeeCourse == null)
                throw new ArgumentNullException(nameof(updatedEmployeeCourse));

            var course = await _dbContext.EmployeeCourse.FindAsync(new object[] { updatedEmployeeCourse.Id }, cancellationToken);

            if (course == null)
                throw new KeyNotFoundException($"EmployeeCourse with Id {updatedEmployeeCourse.Id} was not found.");

      
            course.Remark = updatedEmployeeCourse.Remark;


            await _dbContext.SaveChangesAsync(cancellationToken);
        }



        public async Task<bool> EmployeeCourseProcessApprovalDataAsync(string employeeId)
        {
            var employeecourses = await _dbContext.EmployeeCourse
     .Where(ec => ec.Employee_id == employeeId && ec.Request_status=="Pending for Approval" && ec.IsDelete==false)
     .ToListAsync();

            if (employeecourses == null || !employeecourses.Any())
            {
                return true; 
            }
            

            foreach (var employeecourse in employeecourses)
            {
                
                var approvals = await _dbContext.approvalDatas
                    .Where(a => a.tblvalueid == employeecourse.Id && !a.IsDelete)
                    .ToListAsync();

                if (!approvals.Any())
                     continue;

                if (approvals.All(a => a.Status == Status.Completed || a.Status == Status.Rejected))
                {
                    if (approvals.All(a => a.Status == Status.Completed))
                    {
                        employeecourse.Request_status = "Course Approved";
                        employeecourse.Status = "Ongoing";
                        approvals.ForEach(a => a.IsDelete = true);
                    }
                    else
                    {
                        employeecourse.Request_status = "Not Approved";
                        employeecourse.Status = "Ongoing";
                        approvals.ForEach(a => a.IsDelete = true);
                    }



                }
                else if ((approvals.Any(a => a.Status != Status.Pending)))
                {
                    employeecourse.Request_status = "Not Approved";
                    employeecourse.Status = "Ongoing";
                    approvals.ForEach(a => a.IsDelete = true);
                }
                
                await _dbContext.SaveChangesAsync();
            }

            return true; // Successfully processed approvals
        }

        public async Task<bool> EmployeeCourseProcessApprovalDataSingleAsync(string employeecourseId)
        {
            var employeecourse = await _dbContext.EmployeeCourse.FindAsync(employeecourseId);
            if (employeecourse == null)
            {
                return false;
            }

       

                var approvals = await _dbContext.approvalDatas
                    .Where(a => a.tblvalueid == employeecourse.Id && !a.IsDelete)
                    .ToListAsync();

            if (!approvals.Any())
                return true;

                if (approvals.All(a => a.Status == Status.Completed || a.Status == Status.Rejected))
                {
                    if (approvals.All(a => a.Status == Status.Completed))
                    {
                        employeecourse.Request_status = "Course Approved";
                        employeecourse.Status = "Ongoing";
                        approvals.ForEach(a => a.IsDelete = true);
                    }
                    else
                    {
                        employeecourse.Request_status = "Not Approved";
                        employeecourse.Status = "Ongoing";
                        approvals.ForEach(a => a.IsDelete = true);
                    }



                }
            else if (approvals.All(a => a.Status != Status.Pending))

            {
                employeecourse.Request_status = "Not Approved";
                    employeecourse.Status = "Ongoing";
                    approvals.ForEach(a => a.IsDelete = true);
                }

                await _dbContext.SaveChangesAsync();
            return true;
        }
        public async Task<bool> UpdatesentRequest(string id,string status)
        {
            // Retrieve the course
            var employeecourse = await _dbContext.EmployeeCourse
             .FirstOrDefaultAsync(ec => ec.Id == id && ec.IsDelete == false);

            if (employeecourse == null)
            {
                return false; 
            }

            employeecourse.Request_status = status;
            await _dbContext.SaveChangesAsync();

            return true; // Successfully updated the status
        }

        public async Task<bool> IsCourseAssignedToEmployeeAsync(string courseId)
        {
            return await _dbContext.EmployeeCourse
                .AnyAsync(ec => ec.Course_id == courseId);
        }



        public async Task<bool> DeleteEmployeeCourseAndCourseAsync(string employeeId, string courseId)
        {
            var employeeCourse = await _dbContext.EmployeeCourse
                .FirstOrDefaultAsync(ec => ec.Employee_id == employeeId && ec.Course_id == courseId);

            if (employeeCourse == null)
                return false;

            var course = await _dbContext.Course
                .FirstOrDefaultAsync(c => c.Id == courseId);

            if (course == null)
                return false;

            // Soft delete instead of remove
            employeeCourse.IsDelete = true;
            course.IsDelete = true;

            _dbContext.EmployeeCourse.Update(employeeCourse);
            _dbContext.Course.Update(course);

            await _dbContext.SaveChangesAsync();
            return true;
        }

    }
}
