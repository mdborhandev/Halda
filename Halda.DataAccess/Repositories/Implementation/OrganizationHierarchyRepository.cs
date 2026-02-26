using Halda.Core.DTO.OrganizationFlowchart;
using Halda.Core.Models.Hierarchy;
using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class OrganizationHierarchyRepository : BaseRepository<OrganizationHierarchy, string>, IOrganizationHierarchyRepository
    {
        public OrganizationHierarchyRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }



        public async Task<IEnumerable<Designation>> GetDesignationHierarchyDataAsync(string companyId, string? departmentId = null, int? depth = null)
        {
            var allDesignations = await _dbContext.Designations
                .Where(e => e.CompanyId == companyId && !e.IsDelete &&
                            (departmentId == null || e.DepartmentId == departmentId))
                .ToListAsync();

            var result = new List<Designation>();

            void Traverse(IEnumerable<Designation> currentLevel, int currentDepth)
            {
                // Treat depth == 0 as "no limit"
                if (depth.HasValue && depth > 0 && currentDepth > depth.Value)
                    return;

                foreach (var des in currentLevel)
                {
                    result.Add(des);

                    var children = allDesignations.Where(d => d.ParentDesignationId == des.Id).ToList();
                    Traverse(children, currentDepth + 1);
                }
            }

            var rootDesignations = allDesignations.Where(d => d.ParentDesignationId == null).ToList();
            Traverse(rootDesignations, 1);

            return result;
        }



        public async Task<IEnumerable<Department>> GetDepartmentHierarchyDataAsync(string companyId, int? depth = null)
        {
            var allDepartments = await _dbContext.Departments
                .Where(e => e.CompanyId == companyId && !e.IsDelete)
                .ToListAsync();

            var result = new List<Department>();

            void Traverse(IEnumerable<Department> currentLevel, int currentDepth)
            {
                // If depth is specified and not zero, stop recursion beyond depth
                if (depth.HasValue && depth > 0 && currentDepth > depth.Value)
                    return;

                foreach (var dept in currentLevel)
                {
                    result.Add(dept);

                    var children = allDepartments.Where(d => d.ParentDepartmentId == dept.Id).ToList();
                    Traverse(children, currentDepth + 1);
                }
            }

            var rootDepartments = allDepartments.Where(d => d.ParentDepartmentId == null).ToList();
            Traverse(rootDepartments, 1);

            return result;
        }




        public async Task<IEnumerable<EmployeeHierarchyResult>> GetEmployeeHierarchyDataAsync(string companyId, int? depth = null)
        {
            var allEmployees = await _dbContext.Employees
                .Where(e => e.CompanyId == companyId && !e.IsDelete)
                .ToListAsync();

            var result = new List<EmployeeHierarchyResult>();

            void Traverse(IEnumerable<Employee> currentLevel, int currentDepth)
            {
                if (depth.HasValue && depth > 0 && currentDepth > depth.Value)
                    return;

                foreach (var emp in currentLevel)
                {
                    result.Add(new EmployeeHierarchyResult
                    {
                        Id = emp.Id,
                        ParentEmployeeId = emp.ParentEmployeeId,
                        Fullname = emp.FirstName + " " + emp.LastName,
                        Gender = emp.Gender,
                        JoinDate = emp.JoiningDate,
                        EmployeeCode = emp.EmployeeCode,
                        JobTitle = emp.JobTitle,
                        PhotoPath = emp.PhotoPath,

                    });

                    var children = allEmployees.Where(e => e.ParentEmployeeId == emp.Id).ToList();
                    Traverse(children, currentDepth + 1);
                }
            }

            var rootEmployees = allEmployees.Where(e => e.ParentEmployeeId == null).ToList();
            Traverse(rootEmployees, 1);

            return result;
        }



        public async Task<IEnumerable<TeamHierarchyResult>> GetTeamHierarchyDataAsync(string companyId, string teamname)
        {
            var result = await _dbContext.TeamHierarchy
                .Where(e => e.CompanyId == companyId && e.team_name == teamname && !e.IsDelete)
                .Join(
                    _dbContext.Employees.Where(emp => !emp.IsDelete),
                    team => team.employeeid,
                    emp => emp.Id,
                    (team, emp) => new TeamHierarchyResult
                    {
                        teamHierarchy = team,
                        employeeData = new EmployeeHierarchyResult
                        {
                            Id = emp.Id,
                            ParentEmployeeId = emp.ParentEmployeeId,
                            Fullname = emp.FirstName + " " + emp.LastName,
                            Gender = emp.Gender
                        }
                    }
                )
                .ToListAsync();

            return result;
        }


        //Statistics Data


        public async Task<IEnumerable<StateBarDataResult>> GetStateByAttribute(string companyId,string departmentId=null,string attribute = null,Dictionary<string, List<string>> filters = null)
        {
            var employeeList = await _dbContext.Employees
            .Where(e => e.CompanyId == companyId && (departmentId == null || e.DepartmentId == departmentId))
            .ToListAsync();

            if (filters != null && filters.Any())
            {
                foreach (var filter in filters)
                {
                    var key = filter.Key;
                    var values = filter.Value;

                    if (key == "Gender")
                        employeeList = employeeList.Where(e => values.Contains(e.Gender ?? "Unknown")).ToList();
                    else if (key == "Religion")
                        employeeList = employeeList.Where(e => values.Contains(e.Religion ?? "Unknown")).ToList();
                    else if (key == "MaritalStatus")
                        employeeList = employeeList.Where(e => values.Contains(e.MeritalStatus ?? "Unknown")).ToList();
                    else if (key == "Nationality")
                        employeeList = employeeList.Where(e => values.Contains(e.Nationality ?? "Unknown")).ToList();
                    else if (key == "JobTitle")
                        employeeList = employeeList.Where(e => values.Contains(e.JobTitle ?? "Unknown")).ToList();
                    else if (key == "Location")
                        employeeList = employeeList.Where(e => values.Contains(e.Location ?? "Unknown")).ToList();
                    else if (key == "BloodGroup")
                        employeeList = employeeList.Where(e => values.Contains(e.BloodGroup ?? "Unknown")).ToList();
                    else if (key == "DepartmentId")
                        employeeList = employeeList.Where(e => values.Contains(e.DepartmentId?.ToString() ?? "Unknown")).ToList();
                    else if (key == "DesignationId")
                        employeeList = employeeList.Where(e => values.Contains(e.DesignationId?.ToString() ?? "Unknown")).ToList();
                    else if (key == "LineId")
                        employeeList = employeeList.Where(e => values.Contains(e.LineId?.ToString() ?? "Unknown")).ToList();
                    else if (key == "SectionId")
                        employeeList = employeeList.Where(e => values.Contains(e.SectionId?.ToString() ?? "Unknown")).ToList();
                    else if (key == "FloorId")
                        employeeList = employeeList.Where(e => values.Contains(e.FloorId?.ToString() ?? "Unknown")).ToList();
                    else if (key == "IsActive")
                        employeeList = employeeList.Where(e => values.Contains((e.IsActive ? "Active" : "Inactive"))).ToList();
                }
            }

            if (attribute == "Age")
            {
                var ageData = employeeList
                    .Select(e => new
                    {
                        e.Id,
                        e.ParentEmployeeId,
                        Fullname = e.FirstName + " " + e.LastName,
                        e.Gender,
                        Age = e.DOB.HasValue
                            ? DateTime.UtcNow.Year - e.DOB.Value.Year - (DateTime.UtcNow.DayOfYear < e.DOB.Value.DayOfYear ? 1 : 0)
                            : 0
                    })
                    .Where(e => e.Age >= 0 && e.Age <= 150)
                    .GroupBy(e => $"{(e.Age / 5) * 5}-{((e.Age / 5) * 5) + 4}")
                    .Select(g => new StateBarDataResult
                    {
                        Category = g.Key,
                        count = g.Count(),
                        Employess = g.Select(emp => new EmployeeStateData
                        {
                            Id = emp.Id.ToString(),
                            ParentEmployeeId = emp.ParentEmployeeId,
                            Fullname = emp.Fullname,
                            Gender = emp.Gender,
                            IntData = emp.Age
                        }).ToList()
                    })
                    .OrderBy(x => int.Parse(x.Category.Split('-')[0]))
                    .ToList();

                return ageData;
            }

            else if (attribute == "Gender")
            {
                return employeeList
                    .GroupBy(e => string.IsNullOrEmpty(e.Gender) ? "Unknown" : e.Gender)
                    .Select(g => new StateBarDataResult
                    {
                        Category = g.Key,
                        count = g.Count(),
                        Employess = g.Select(e => new EmployeeStateData
                        {
                            Id = e.Id.ToString(),
                            ParentEmployeeId = e.ParentEmployeeId,
                            Fullname = e.FirstName + " " + e.LastName,
                            Gender = e.Gender,
                            StringData = e.Gender
                        }).ToList()
                    })
                    .ToList();
            }

            else if (attribute == "Religion")
            {
                return employeeList
                    .GroupBy(e => string.IsNullOrEmpty(e.Religion) ? "Unknown" : e.Religion)
                    .Select(g => new StateBarDataResult
                    {
                        Category = g.Key,
                        count = g.Count(),
                        Employess = g.Select(e => new EmployeeStateData
                        {
                            Id = e.Id.ToString(),
                            ParentEmployeeId = e.ParentEmployeeId,
                            Fullname = e.FirstName + " " + e.LastName,
                            StringData = e.Religion
                        }).ToList()
                    })
                    .ToList();
            }

            else if (attribute == "MaritalStatus")
            {
                return employeeList
                    .GroupBy(e => string.IsNullOrEmpty(e.MeritalStatus) ? "Unknown" : e.MeritalStatus)
                    .Select(g => new StateBarDataResult
                    {
                        Category = g.Key,
                        count = g.Count(),
                        Employess = g.Select(e => new EmployeeStateData
                        {
                            Id = e.Id.ToString(),
                            ParentEmployeeId = e.ParentEmployeeId,
                            Fullname = e.FirstName + " " + e.LastName,
                            StringData = e.MeritalStatus
                        }).ToList()
                    })
                    .ToList();
            }

            else if (attribute == "Nationality")
            {
                return employeeList
                    .GroupBy(e => string.IsNullOrEmpty(e.Nationality) ? "Unknown" : e.Nationality)
                    .Select(g => new StateBarDataResult
                    {
                        Category = g.Key,
                        count = g.Count(),
                        Employess = g.Select(e => new EmployeeStateData
                        {
                            Id = e.Id.ToString(),
                            ParentEmployeeId = e.ParentEmployeeId,
                            Fullname = e.FirstName + " " + e.LastName,
                            StringData = e.Nationality
                        }).ToList()
                    })
                    .ToList();
            }

            else if (attribute == "FloorId")
            {
                return employeeList
                    .GroupBy(e => e.FloorId?.ToString() ?? "Unknown")
                    .Select(g => new StateBarDataResult
                    {
                        Category = g.Key,
                        count = g.Count(),
                        Employess = g.Select(e => new EmployeeStateData
                        {
                            Id = e.Id.ToString(),
                            ParentEmployeeId = e.ParentEmployeeId,
                            Fullname = e.FirstName + " " + e.LastName,
                            StringData = g.Key
                        }).ToList()
                    })
                    .ToList();
            }

            else if (attribute == "LineId")
            {
                return employeeList
                    .GroupBy(e => e.LineId?.ToString() ?? "Unknown")
                    .Select(g => new StateBarDataResult
                    {
                        Category = g.Key,
                        count = g.Count(),
                        Employess = g.Select(e => new EmployeeStateData
                        {
                            Id = e.Id.ToString(),
                            ParentEmployeeId = e.ParentEmployeeId,
                            Fullname = e.FirstName + " " + e.LastName,
                            StringData = g.Key
                        }).ToList()
                    })
                    .ToList();
            }

            else if (attribute == "SectionId")
            {
                return employeeList
                    .GroupBy(e => e.SectionId?.ToString() ?? "Unknown")
                    .Select(g => new StateBarDataResult
                    {
                        Category = g.Key,
                        count = g.Count(),
                        Employess = g.Select(e => new EmployeeStateData
                        {
                            Id = e.Id.ToString(),
                            ParentEmployeeId = e.ParentEmployeeId,
                            Fullname = e.FirstName + " " + e.LastName,
                            StringData = g.Key
                        }).ToList()
                    })
                    .ToList();
            }

            else if (attribute == "DepartmentId")
            {
                return employeeList
                    .GroupBy(e => e.DepartmentId?.ToString() ?? "Unknown")
                    .Select(g => new StateBarDataResult
                    {
                        Category = g.Key,
                        count = g.Count(),
                        Employess = g.Select(e => new EmployeeStateData
                        {
                            Id = e.Id.ToString(),
                            ParentEmployeeId = e.ParentEmployeeId,
                            Fullname = e.FirstName + " " + e.LastName,
                            StringData = g.Key
                        }).ToList()
                    })
                    .ToList();
            }

            else if (attribute == "JobTitle")
            {
                return employeeList
                    .GroupBy(e => string.IsNullOrEmpty(e.JobTitle) ? "Unknown" : e.JobTitle)
                    .Select(g => new StateBarDataResult
                    {
                        Category = g.Key,
                        count = g.Count(),
                        Employess = g.Select(e => new EmployeeStateData
                        {
                            Id = e.Id.ToString(),
                            ParentEmployeeId = e.ParentEmployeeId,
                            Fullname = e.FirstName + " " + e.LastName,
                            StringData = e.JobTitle
                        }).ToList()
                    })
                    .ToList();
            }

            else if (attribute == "IsActive")
            {
                return employeeList
                    .GroupBy(e => e.IsActive ? "Active" : "Inactive") 
                    .Select(g => new StateBarDataResult
                    {
                        Category = g.Key,
                        count = g.Count(),
                        Employess = g.Select(e => new EmployeeStateData
                        {
                            Id = e.Id.ToString(),
                            ParentEmployeeId = e.ParentEmployeeId,
                            Fullname = e.FirstName + " " + e.LastName,
                            BoolData = e.IsActive
                        }).ToList()
                    })
                    .ToList();
            }

            else if (attribute == "Location")
            {
                return employeeList
                    .GroupBy(e => string.IsNullOrEmpty(e.Location) ? "Unknown" : e.Location)
                    .Select(g => new StateBarDataResult
                    {
                        Category = g.Key,
                        count = g.Count(),
                        Employess = g.Select(e => new EmployeeStateData
                        {
                            Id = e.Id.ToString(),
                            ParentEmployeeId = e.ParentEmployeeId,
                            Fullname = e.FirstName + " " + e.LastName,
                            StringData = e.Location
                        }).ToList()
                    })
                    .ToList();
            }

            else if (attribute == "BloodGroup")
            {
                return employeeList
                    .GroupBy(e => string.IsNullOrEmpty(e.BloodGroup) ? "Unknown" : e.BloodGroup)
                    .Select(g => new StateBarDataResult
                    {
                        Category = g.Key,
                        count = g.Count(),
                        Employess = g.Select(e => new EmployeeStateData
                        {
                            Id = e.Id.ToString(),
                            ParentEmployeeId = e.ParentEmployeeId,
                            Fullname = e.FirstName + " " + e.LastName,
                            StringData = e.BloodGroup
                        }).ToList()
                    })
                    .ToList();
            }
            else if (attribute == "DesignationId")
            {
                return employeeList
                    .GroupBy(e => e.DesignationId?.ToString() ?? "Unknown")
                    .Select(g => new StateBarDataResult
                    {
                        Category = g.Key,
                        count = g.Count(),
                        Employess = g.Select(e => new EmployeeStateData
                        {
                            Id = e.Id.ToString(),
                            ParentEmployeeId = e.ParentEmployeeId,
                            Fullname = e.FirstName + " " + e.LastName,
                            StringData = g.Key
                        }).ToList()
                    })
                    .ToList();
            }


            return Enumerable.Empty<StateBarDataResult>();
        }




        public async Task<List<string>> GetUniqueAttributeValues(string companyId, string attributeName)
        {
            var employees = await _dbContext.Employees
                .Where(e => e.CompanyId == companyId && !e.IsDelete)
                .ToListAsync();

            List<string> values = attributeName switch
            {
                "Gender" => employees.Select(e => e.Gender ?? "Unknown").Distinct().ToList(),
                "Religion" => employees.Select(e => e.Religion ?? "Unknown").Distinct().ToList(),
                "MaritalStatus" => employees.Select(e => e.MeritalStatus ?? "Unknown").Distinct().ToList(),
                "Nationality" => employees.Select(e => e.Nationality ?? "Unknown").Distinct().ToList(),
                "JobTitle" => employees.Select(e => e.JobTitle ?? "Unknown").Distinct().ToList(),
                "Location" => employees.Select(e => e.Location ?? "Unknown").Distinct().ToList(),
                "BloodGroup" => employees.Select(e => e.BloodGroup ?? "Unknown").Distinct().ToList(),
                "DepartmentId" => employees.Select(e => e.DepartmentId?.ToString() ?? "Unknown").Distinct().ToList(),
                "DesignationId" => employees.Select(e => e.DesignationId?.ToString() ?? "Unknown").Distinct().ToList(),
                "LineId" => employees.Select(e => e.LineId?.ToString() ?? "Unknown").Distinct().ToList(),
                "SectionId" => employees.Select(e => e.SectionId?.ToString() ?? "Unknown").Distinct().ToList(),
                "FloorId" => employees.Select(e => e.FloorId?.ToString() ?? "Unknown").Distinct().ToList(),
                "IsActive" => employees.Select(e => e.IsActive ? "Active" : "Inactive").Distinct().ToList(),
                _ => new List<string>()
            };

            return values;
        }


        public async Task<List<string>> GetUniqueTeamNamesAsync(string companyId)
        {
            var uniqueTeamNames = await _dbContext.TeamHierarchy
                .Where(t => t.CompanyId == companyId && !t.IsDelete)
                .Select(t => t.team_name)
                .Distinct()
                .ToListAsync();

            return uniqueTeamNames;
        }

        public async Task<List<(string ProjectId, string ProjectName)>> GetUniqueProjectsAsync(string companyId)
        {
            var uniqueProjects = await _dbContext.ProjectHierarchy
                .Where(p => p.CompanyId == companyId && !p.IsDelete)
                .Select(p => new { p.projectid, p.projectname })
                .Distinct()
                .ToListAsync();

            return uniqueProjects
                .Select(p => (p.projectid, p.projectname))
                .ToList();
        }

        public async Task<List<ProjectHierarchy>> GetProjectHierarchyByProjectIdAsync(string projectId)
        {
            return await _dbContext.ProjectHierarchy
                .Where(p => p.projectid == projectId) 
                .ToListAsync();
        }



        /// /////////////////////// Department //////////////////////////

        public async Task<Dictionary<string, int>> GetEmployeeStatisticsAsync(string companyId)
        {
            var query = _dbContext.Employees
                .Where(e => e.CompanyId == companyId && !e.IsDelete);

            var total = await query.CountAsync();
            var male = await query.CountAsync(e => e.Gender == "Male");
            var female = await query.CountAsync(e => e.Gender == "Female");
            var managers = await query.CountAsync(e =>
                e.JobTitle != null && e.JobTitle.ToLower().Contains("manager"));

            return new Dictionary<string, int>
    {
        { "Total", total },
        { "Male", male },
        { "Female", female },
        { "Managers", managers }
    };
        }




        public async Task<Dictionary<int, int>> GetEmployeeCountByDepthAsync(string companyId, int? maxDepth = null)
        {
            var employees = await _dbContext.Employees
                .Where(e => e.CompanyId == companyId && !e.IsDelete)
                .ToListAsync();

            var lookup = employees.ToLookup(e => e.ParentEmployeeId);

            var depthCounts = new Dictionary<int, int>();

            void Traverse(string? parentId, int currentDepth)
            {
                if (maxDepth.HasValue && currentDepth > maxDepth.Value)
                    return;

                var children = lookup[parentId];

                if (children.Any())
                {
                    if (!depthCounts.ContainsKey(currentDepth))
                        depthCounts[currentDepth] = 0;

                    depthCounts[currentDepth] += children.Count();

                    foreach (var child in children)
                    {
                        Traverse(child.Id, currentDepth + 1);
                    }
                }
            }

            Traverse(null, 1);

            return depthCounts;
        }





        public async Task<Dictionary<string, List<StateBarDataResult>>> GetStateByAttributeforDepartments(string companyId, string attribute = null)
        {
            var employeeList = await _dbContext.Employees
                .Where(e => e.CompanyId == companyId)
                .ToListAsync();

            if (attribute == "Age")
            {
                var ageData = employeeList
                    .Select(e => new
                    {
                        e.Id,
                        e.ParentEmployeeId,
                        Fullname = e.FirstName + " " + e.LastName,
                        e.Gender,
                        e.DepartmentId,
                        Age = e.DOB.HasValue
                            ? DateTime.UtcNow.Year - e.DOB.Value.Year - (DateTime.UtcNow.DayOfYear < e.DOB.Value.DayOfYear ? 1 : 0)
                            : 0
                    })
                    .Where(e => e.Age >= 0 && e.Age <= 150)
                    .GroupBy(e => new { e.DepartmentId, AgeRange = $"{(e.Age / 5) * 5}-{((e.Age / 5) * 5) + 4}" })
                    .Select(g => new
                    {
                        DepartmentId = g.Key.DepartmentId ?? "Unknown",
                        Result = new StateBarDataResult
                        {
                            Category = g.Key.AgeRange,
                            count = g.Count(),
                            Employess = g.Select(emp => new EmployeeStateData
                            {
                                Id = emp.Id.ToString(),
                                ParentEmployeeId = emp.ParentEmployeeId,
                                Fullname = emp.Fullname,
                                Gender = emp.Gender,
                                IntData = emp.Age
                            }).ToList()
                        }
                    })
                    .GroupBy(x => x.DepartmentId)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(x => x.Result).OrderBy(x => int.Parse(x.Category.Split('-')[0])).ToList()
                    );

                return ageData;
            }

            else if (attribute == "Gender")
            {
                return employeeList
                    .GroupBy(e => new { e.DepartmentId, Gender = string.IsNullOrEmpty(e.Gender) ? "Unknown" : e.Gender })
                    .Select(g => new
                    {
                        DepartmentId = g.Key.DepartmentId ?? "Unknown",
                        Result = new StateBarDataResult
                        {
                            Category = g.Key.Gender,
                            count = g.Count(),
                            Employess = g.Select(e => new EmployeeStateData
                            {
                                Id = e.Id.ToString(),
                                ParentEmployeeId = e.ParentEmployeeId,
                                Fullname = e.FirstName + " " + e.LastName,
                                Gender = e.Gender,
                                StringData = e.Gender
                            }).ToList()
                        }
                    })
                    .GroupBy(x => x.DepartmentId)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(x => x.Result).OrderBy(x => x.Category).ToList()
                    );
            }

            else if (attribute == "Religion")
            {
                return employeeList
                    .GroupBy(e => new { e.DepartmentId, Religion = string.IsNullOrEmpty(e.Religion) ? "Unknown" : e.Religion })
                    .Select(g => new
                    {
                        DepartmentId = g.Key.DepartmentId ?? "Unknown",
                        Result = new StateBarDataResult
                        {
                            Category = g.Key.Religion,
                            count = g.Count(),
                            Employess = g.Select(e => new EmployeeStateData
                            {
                                Id = e.Id.ToString(),
                                ParentEmployeeId = e.ParentEmployeeId,
                                Fullname = e.FirstName + " " + e.LastName,
                                StringData = e.Religion
                            }).ToList()
                        }
                    })
                    .GroupBy(x => x.DepartmentId)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(x => x.Result).OrderBy(x => x.Category).ToList()
                    );
            }

            else if (attribute == "MaritalStatus")
            {
                return employeeList
                    .GroupBy(e => new { e.DepartmentId, MaritalStatus = string.IsNullOrEmpty(e.MeritalStatus) ? "Unknown" : e.MeritalStatus })
                    .Select(g => new
                    {
                        DepartmentId = g.Key.DepartmentId ?? "Unknown",
                        Result = new StateBarDataResult
                        {
                            Category = g.Key.MaritalStatus,
                            count = g.Count(),
                            Employess = g.Select(e => new EmployeeStateData
                            {
                                Id = e.Id.ToString(),
                                ParentEmployeeId = e.ParentEmployeeId,
                                Fullname = e.FirstName + " " + e.LastName,
                                StringData = e.MeritalStatus
                            }).ToList()
                        }
                    })
                    .GroupBy(x => x.DepartmentId)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(x => x.Result).OrderBy(x => x.Category).ToList()
                    );
            }

            else if (attribute == "Nationality")
            {
                return employeeList
                    .GroupBy(e => new { e.DepartmentId, Nationality = string.IsNullOrEmpty(e.Nationality) ? "Unknown" : e.Nationality })
                    .Select(g => new
                    {
                        DepartmentId = g.Key.DepartmentId ?? "Unknown",
                        Result = new StateBarDataResult
                        {
                            Category = g.Key.Nationality,
                            count = g.Count(),
                            Employess = g.Select(e => new EmployeeStateData
                            {
                                Id = e.Id.ToString(),
                                ParentEmployeeId = e.ParentEmployeeId,
                                Fullname = e.FirstName + " " + e.LastName,
                                StringData = e.Nationality
                            }).ToList()
                        }
                    })
                    .GroupBy(x => x.DepartmentId)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(x => x.Result).OrderBy(x => x.Category).ToList()
                    );
            }

            else if (attribute == "FloorId")
            {
                return employeeList
                    .GroupBy(e => new { e.DepartmentId, FloorId = e.FloorId?.ToString() ?? "Unknown" })
                    .Select(g => new
                    {
                        DepartmentId = g.Key.DepartmentId ?? "Unknown",
                        Result = new StateBarDataResult
                        {
                            Category = g.Key.FloorId,
                            count = g.Count(),
                            Employess = g.Select(e => new EmployeeStateData
                            {
                                Id = e.Id.ToString(),
                                ParentEmployeeId = e.ParentEmployeeId,
                                Fullname = e.FirstName + " " + e.LastName,
                                StringData = g.Key.FloorId
                            }).ToList()
                        }
                    })
                    .GroupBy(x => x.DepartmentId)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(x => x.Result).OrderBy(x => x.Category).ToList()
                    );
            }

            else if (attribute == "LineId")
            {
                return employeeList
                    .GroupBy(e => new { e.DepartmentId, LineId = e.LineId?.ToString() ?? "Unknown" })
                    .Select(g => new
                    {
                        DepartmentId = g.Key.DepartmentId ?? "Unknown",
                        Result = new StateBarDataResult
                        {
                            Category = g.Key.LineId,
                            count = g.Count(),
                            Employess = g.Select(e => new EmployeeStateData
                            {
                                Id = e.Id.ToString(),
                                ParentEmployeeId = e.ParentEmployeeId,
                                Fullname = e.FirstName + " " + e.LastName,
                                StringData = g.Key.LineId
                            }).ToList()
                        }
                    })
                    .GroupBy(x => x.DepartmentId)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(x => x.Result).OrderBy(x => x.Category).ToList()
                    );
            }

            else if (attribute == "SectionId")
            {
                return employeeList
                    .GroupBy(e => new { e.DepartmentId, SectionId = e.SectionId?.ToString() ?? "Unknown" })
                    .Select(g => new
                    {
                        DepartmentId = g.Key.DepartmentId ?? "Unknown",
                        Result = new StateBarDataResult
                        {
                            Category = g.Key.SectionId,
                            count = g.Count(),
                            Employess = g.Select(e => new EmployeeStateData
                            {
                                Id = e.Id.ToString(),
                                ParentEmployeeId = e.ParentEmployeeId,
                                Fullname = e.FirstName + " " + e.LastName,
                                StringData = g.Key.SectionId
                            }).ToList()
                        }
                    })
                    .GroupBy(x => x.DepartmentId)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(x => x.Result).OrderBy(x => x.Category).ToList()
                    );
            }

            else if (attribute == "DepartmentId")
            {
                return employeeList
                    .GroupBy(e => new { e.DepartmentId, Department = e.DepartmentId?.ToString() ?? "Unknown" })
                    .Select(g => new
                    {
                        DepartmentId = g.Key.DepartmentId ?? "Unknown",
                        Result = new StateBarDataResult
                        {
                            Category = g.Key.Department,
                            count = g.Count(),
                            Employess = g.Select(e => new EmployeeStateData
                            {
                                Id = e.Id.ToString(),
                                ParentEmployeeId = e.ParentEmployeeId,
                                Fullname = e.FirstName + " " + e.LastName,
                                StringData = g.Key.Department
                            }).ToList()
                        }
                    })
                    .GroupBy(x => x.DepartmentId)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(x => x.Result).OrderBy(x => x.Category).ToList()
                    );
            }

            else if (attribute == "JobTitle")
            {
                return employeeList
                    .GroupBy(e => new { e.DepartmentId, JobTitle = string.IsNullOrEmpty(e.JobTitle) ? "Unknown" : e.JobTitle })
                    .Select(g => new
                    {
                        DepartmentId = g.Key.DepartmentId ?? "Unknown",
                        Result = new StateBarDataResult
                        {
                            Category = g.Key.JobTitle,
                            count = g.Count(),
                            Employess = g.Select(e => new EmployeeStateData
                            {
                                Id = e.Id.ToString(),
                                ParentEmployeeId = e.ParentEmployeeId,
                                Fullname = e.FirstName + " " + e.LastName,
                                StringData = e.JobTitle
                            }).ToList()
                        }
                    })
                    .GroupBy(x => x.DepartmentId)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(x => x.Result).OrderBy(x => x.Category).ToList()
                    );
            }

            else if (attribute == "IsActive")
            {
                return employeeList
                    .GroupBy(e => new { e.DepartmentId, Status = e.IsActive ? "Active" : "Inactive" })
                    .Select(g => new
                    {
                        DepartmentId = g.Key.DepartmentId ?? "Unknown",
                        Result = new StateBarDataResult
                        {
                            Category = g.Key.Status,
                            count = g.Count(),
                            Employess = g.Select(e => new EmployeeStateData
                            {
                                Id = e.Id.ToString(),
                                ParentEmployeeId = e.ParentEmployeeId,
                                Fullname = e.FirstName + " " + e.LastName,
                                BoolData = e.IsActive
                            }).ToList()
                        }
                    })
                    .GroupBy(x => x.DepartmentId)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(x => x.Result).OrderBy(x => x.Category).ToList()
                    );
            }

            else if (attribute == "Location")
            {
                return employeeList
                    .GroupBy(e => new { e.DepartmentId, Location = string.IsNullOrEmpty(e.Location) ? "Unknown" : e.Location })
                    .Select(g => new
                    {
                        DepartmentId = g.Key.DepartmentId ?? "Unknown",
                        Result = new StateBarDataResult
                        {
                            Category = g.Key.Location,
                            count = g.Count(),
                            Employess = g.Select(e => new EmployeeStateData
                            {
                                Id = e.Id.ToString(),
                                ParentEmployeeId = e.ParentEmployeeId,
                                Fullname = e.FirstName + " " + e.LastName,
                                StringData = e.Location
                            }).ToList()
                        }
                    })
                    .GroupBy(x => x.DepartmentId)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(x => x.Result).OrderBy(x => x.Category).ToList()
                    );
            }

            else if (attribute == "BloodGroup")
            {
                return employeeList
                    .GroupBy(e => new { e.DepartmentId, BloodGroup = string.IsNullOrEmpty(e.BloodGroup) ? "Unknown" : e.BloodGroup })
                    .Select(g => new
                    {
                        DepartmentId = g.Key.DepartmentId ?? "Unknown",
                        Result = new StateBarDataResult
                        {
                            Category = g.Key.BloodGroup,
                            count = g.Count(),
                            Employess = g.Select(e => new EmployeeStateData
                            {
                                Id = e.Id.ToString(),
                                ParentEmployeeId = e.ParentEmployeeId,
                                Fullname = e.FirstName + " " + e.LastName,
                                StringData = e.BloodGroup
                            }).ToList()
                        }
                    })
                    .GroupBy(x => x.DepartmentId)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(x => x.Result).OrderBy(x => x.Category).ToList()
                    );
            }
            else if (attribute == "DesignationId")
            {
                return employeeList
                    .GroupBy(e => new { e.DepartmentId, DesignationId = e.DesignationId?.ToString() ?? "Unknown" })
                    .Select(g => new
                    {
                        DepartmentId = g.Key.DepartmentId ?? "Unknown",
                        Result = new StateBarDataResult
                        {
                            Category = g.Key.DesignationId,
                            count = g.Count(),
                            Employess = g.Select(e => new EmployeeStateData
                            {
                                Id = e.Id.ToString(),
                                ParentEmployeeId = e.ParentEmployeeId,
                                Fullname = e.FirstName + " " + e.LastName,
                                StringData = g.Key.DesignationId
                            }).ToList()
                        }
                    })
                    .GroupBy(x => x.DepartmentId)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(x => x.Result).OrderBy(x => x.Category).ToList()
                    );
            }

            return new Dictionary<string, List<StateBarDataResult>>();
        }




        public async Task<Dictionary<string, object>> GetServiceLengthStatisticsAsync(string companyId)
        {
            var now = DateTime.UtcNow;

            var employees = await _dbContext.Employees
                .Where(e => e.CompanyId == companyId && !e.IsDelete && e.JoiningDate != null)
                .ToListAsync();

            var serviceGroups = new Dictionary<string, int>
    {
        { "0-1", 0 },
        { "1-3", 0 },
        { "3-5", 0 },
        { "5-10", 0 },
        { "10-15", 0 },
        { "15-20", 0 },
        { "20+", 0 }
    };

            foreach (var emp in employees)
            {
                var years = (now - emp.JoiningDate.Value).TotalDays / 365.25;

                if (years < 1)
                    serviceGroups["0-1"]++;
                else if (years < 3)
                    serviceGroups["1-3"]++;
                else if (years < 5)
                    serviceGroups["3-5"]++;
                else if (years < 10)
                    serviceGroups["5-10"]++;
                else if (years < 15)
                    serviceGroups["10-15"]++;
                else if (years < 20)
                    serviceGroups["15-20"]++;
                else
                    serviceGroups["20+"]++;
            }

            int total = employees.Count;

            var result = serviceGroups.ToDictionary(
                kv => kv.Key,
                kv => new
                {
                    Count = kv.Value,
                    Percentage = total > 0 ? Math.Round((kv.Value * 100.0) / total, 2) : 0
                });

            return new Dictionary<string, object>
    {
        { "TotalEmployees", total },
        { "ServiceDistribution", result }
    };
        }






        //After Design Update

        public class DesignationEmployeesDto
        {
            public Designation Designation { get; set; }
            public List<string> EmployeeIds { get; set; }
            public int EmployeeCount => EmployeeIds?.Count ?? 0;
        }

        public async Task<IEnumerable<DesignationEmployeesDto>> GetDesignationsByCompanyIdAsync(string cid)
        {
            try
            {

                var designations = await _dbContext.Designations
                    .Where(d => d.CompanyId == cid)
                    .ToListAsync();

                var employeeGroups = await _dbContext.Employees
                    .Where(e => e.CompanyId == cid && e.DesignationId != null)
                    .GroupBy(e => e.DesignationId)
                    .ToDictionaryAsync(g => g.Key, g => g.Select(e => e.Id.ToString()).ToList());

                var result = designations.Select(d => new DesignationEmployeesDto
                {
                    Designation = d,
                    EmployeeIds = employeeGroups.TryGetValue(d.Id, out var empIds) ? empIds : new List<string>()
                });

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }



        public class DesignationEmployeesDeatilsDto
        {
            public Designation Designation { get; set; }
            public List<Employee> Employees { get; set; }
        }

        public async Task<IEnumerable<DesignationEmployeesDeatilsDto>> GetDesignationWithEmployeesByCompanyIdAsync(string cid)
        {
            try
            {
                var designations = await _dbContext.Designations
                    .Where(d => d.CompanyId == cid)
                    .ToListAsync();

                var employees = await _dbContext.Employees
                    .Where(e => e.CompanyId == cid && e.DesignationId != null)
                    .ToListAsync();

                var employeeGroups = employees
                    .GroupBy(e => e.DesignationId)
                    .ToDictionary(g => g.Key, g => g.ToList());

                var result = designations.Select(d => new DesignationEmployeesDeatilsDto
                {
                    Designation = d,
                    Employees = employeeGroups.TryGetValue(d.Id, out var emps) ? emps : new List<Employee>()
                });

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }




        public class DepartmentEmployeesDto
        {
            public Department Department { get; set; }
            public List<string> EmployeeIds { get; set; }
            public int EmployeeCount => EmployeeIds?.Count ?? 0;
        }
        public async Task<IEnumerable<DepartmentEmployeesDto>> GetDepartmentsByCompanyIdAsync(string cid)
        {
            try
            {
                var departments = await _dbContext.Departments
                    .Where(d => d.CompanyId == cid)
                    .ToListAsync();

                var employeeGroups = await _dbContext.Employees
                    .Where(e => e.CompanyId == cid && e.DepartmentId != null)
                    .GroupBy(e => e.DepartmentId)
                    .ToDictionaryAsync(g => g.Key, g => g.Select(e => e.Id.ToString()).ToList());

                var result = departments.Select(d => new DepartmentEmployeesDto
                {
                    Department = d,
                    EmployeeIds = employeeGroups.TryGetValue(d.Id, out var empIds) ? empIds : new List<string>()
                });

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }





        public class DepartmentEmployeesDetailsDto
        {
            public Department Department { get; set; }
            public List<Employee> Employees { get; set; }
        }

        public async Task<IEnumerable<DepartmentEmployeesDetailsDto>> GetDepartmentsWithEmployeesByCompanyIdAsync(string cid)
        {
            try
            {
                var departments = await _dbContext.Departments
                    .Where(d => d.CompanyId == cid)
                    .ToListAsync();

                var employees = await _dbContext.Employees
                    .Where(e => e.CompanyId == cid && e.DepartmentId != null)
                    .ToListAsync();

                var employeeGroups = employees
                    .GroupBy(e => e.DepartmentId)
                    .ToDictionary(g => g.Key, g => g.ToList());

                var result = departments.Select(d => new DepartmentEmployeesDetailsDto
                {
                    Department = d,
                    Employees = employeeGroups.TryGetValue(d.Id, out var emps) ? emps : new List<Employee>()
                });

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }



        public async Task<List<Employee>> GetEmployeesByIdsAsync(List<string> employeeIds)
        {
            if (employeeIds == null || !employeeIds.Any())
                return new List<Employee>();

            return await _dbContext.Employees
                .Where(e => employeeIds.Contains(e.Id))
                .ToListAsync();
        }


        public class EmployeeRetirementInfoDto
        {
            public string EmployeeId { get; set; }
            public string FullName { get; set; }

            public string Department { get; set; }
            public string Designation { get; set; }
            public string PhotoPath { get; set; }
            public string ParentEmployeeId { get; set; }

            public List<ChildEmployeeDto> ChildrenDetails { get; set; }
            public int CountAge65 { get; set; }
            public int CountWillBe65In1To2Years { get; set; }
            public int CountWillBe65In3To5Years { get; set; }
            public double PercentageWillBe65In5Years { get; set; }
        }


        public class ChildEmployeeDto
        {
            public string Id { get; set; }
            public string FullName { get; set; }
            public int CurrentAge { get; set; }
            public int YearsTo65 { get; set; }
            public string Designation { get; set; }
            public string Department { get; set; }
        }


        public async Task<List<EmployeeRetirementInfoDto>> GetEmployeeRetirementInfoAsync(string companyId)
        {
            var currentDate = DateTime.UtcNow;

            var employees = await _dbContext.Employees
                .Where(e => e.CompanyId == companyId)
                .Include(e => e.Designation)
                .Include(e => e.Department)
                .ToListAsync();

            var results = new List<EmployeeRetirementInfoDto>();

            foreach (var emp in employees)
            {
                var children = employees
                    .Where(c => c.ParentEmployeeId == emp.Id && c.DOB != null)
                    .Select(c =>
                    {
                        var age = (int)((currentDate - c.DOB.Value).TotalDays / 365.25);
                        return new
                        {
                            Employee = c,
                            YearsTo65 = 65 - age,
                            CurrentAge = age
                        };
                    })
                    .ToList();

                var turning65Now = children.Count(c => c.CurrentAge == 65);
                var willBe65In1To2 = children.Count(c => c.YearsTo65 > 0 && c.YearsTo65 <= 2);
                var willBe65In3To5 = children.Count(c => c.YearsTo65 > 2 && c.YearsTo65 <= 5);
                var total = children.Count;
                var percent65In5Years = total > 0
                    ? Math.Round((double)(willBe65In1To2 + willBe65In3To5) / total * 100, 2)
                    : 0;

                results.Add(new EmployeeRetirementInfoDto
                {
                    EmployeeId = emp.Id,
                    FullName = emp.FirstName + " " + emp.LastName,
                    Department = emp.Department?.DeptName ?? "Unknown",
                    Designation = emp.Designation?.DesigName ?? "Unknown",
                    PhotoPath = emp.PhotoPath ?? string.Empty, // assuming emp has PhotoPath property
                    ParentEmployeeId=emp.ParentEmployeeId,

                    ChildrenDetails = children.Select(c => new ChildEmployeeDto
                    {
                        Id = c.Employee.Id,
                        FullName = c.Employee.FirstName + " " + c.Employee.LastName,
                        CurrentAge = c.CurrentAge,
                        YearsTo65 = c.YearsTo65,
                        Designation = c.Employee.Designation?.DesigName ?? "Unknown",
                        Department = c.Employee.Department?.DeptName ?? "Unknown"
                    }).ToList(),

                    CountAge65 = turning65Now,
                    CountWillBe65In1To2Years = willBe65In1To2,
                    CountWillBe65In3To5Years = willBe65In3To5,
                    PercentageWillBe65In5Years = percent65In5Years
                });

            }

            return results;
        }


        //Vacency Chart
        public class SimpleEmployeeDto
        {
            public string Id { get; set; }
            public string FullName { get; set; }
            public string Department { get; set; }
            public string Designation { get; set; }
        }

        public class DesignationVacancyDto
        {
            public string DesignationName { get; set; }
            public string DepartmentName { get; set; }
            public int MaxPosition { get; set; }
            public int CurrentEmployees { get; set; }
            public int FreePositions { get; set; }
            public List<SimpleEmployeeDto> Employees { get; set; }
        }

        public class EntityDesignationHierarchyDto
        {
            public string EntityKey { get; set; } 
            public object EntityObject { get; set; } 
            public List<DesignationVacancyDto> RelatedDesignations { get; set; }
        }


        public async Task<List<EntityDesignationHierarchyDto>> GetDesignationHierarchyByAttributeAsync(string companyId, string attribute)
        {
            var employees = await _dbContext.Employees
                .Where(e => e.CompanyId == companyId)
                .Include(e => e.Designation)
                .Include(e => e.Department)
                .ToListAsync();

            var designations = await _dbContext.Designations
                .Where(d => d.CompanyId == companyId)
                .ToListAsync();

            var result = new List<EntityDesignationHierarchyDto>();

            if (attribute.ToLower() == "employee")
            {
                foreach (var emp in employees)
                {
                    var childDesignations = designations
                        .Where(d => d.ParentDesignationId == emp.DesignationId)
                        .ToList();

                    var designationResults = new List<DesignationVacancyDto>();

                    foreach (var desig in childDesignations)
                    {
                        var assignedEmployees = employees.Where(e => e.DesignationId == desig.Id).ToList();

                        var maxEmp = int.TryParse(desig.MaxEmployee, out var parsedMax) ? parsedMax : 0;

                        designationResults.Add(new DesignationVacancyDto
                        {
                            DesignationName = desig.DesigName,
                            DepartmentName = assignedEmployees.FirstOrDefault()?.Department?.DeptName ?? "Unknown",
                            MaxPosition = maxEmp,
                            CurrentEmployees = assignedEmployees.Count,
                            FreePositions = maxEmp - assignedEmployees.Count,
                            Employees = assignedEmployees.Select(e => new SimpleEmployeeDto
                            {
                                Id = e.Id,
                                FullName = e.FirstName + " " + e.LastName,
                                Department = e.Department?.DeptName,
                                Designation = e.Designation?.DesigName
                            }).ToList()
                        });
                    }

                    result.Add(new EntityDesignationHierarchyDto
                    {
                        EntityKey = emp.Id,
                        EntityObject = new
                        {
                            emp.Id,
                            FullName = emp.FirstName + " " + emp.LastName,
                            emp.PhotoPath,
                            Department = emp.Department?.DeptName,
                            Designation = emp.Designation?.DesigName,
                            ParentId = emp.ParentEmployeeId
                        },
                        RelatedDesignations = designationResults
                    });
                }
            }
            else if (attribute.ToLower() == "department")
            {
                var departments = _dbContext.Departments
     .Where(d => d.CompanyId == companyId)
     .Select(d => new
     {
         DeptCode = d.DeptCode,
         DepartmentName = d.DeptName,
         ParentDepartmentId = d.ParentDepartmentId,
         Id = d.Id
     })
     .ToList();
                foreach (var dept in departments)
                {
                    var deptDesignations = designations
                        .Where(d => d.DepartmentId == dept.Id)
                        .ToList();

                    var designationResults = new List<DesignationVacancyDto>();

                    foreach (var desig in deptDesignations)
                    {
                        var assignedEmployees = employees.Where(e => e.DesignationId == desig.Id).ToList();

                        var maxEmp = int.TryParse(desig.MaxEmployee, out var parsedMax) ? parsedMax : 0;

                        designationResults.Add(new DesignationVacancyDto
                        {
                            DesignationName = desig.DesigName,
                            DepartmentName = dept.DepartmentName,
                            MaxPosition = maxEmp,
                            CurrentEmployees = assignedEmployees.Count,
                            FreePositions = maxEmp - assignedEmployees.Count,
                            Employees = assignedEmployees.Select(e => new SimpleEmployeeDto
                            {
                                Id = e.Id,
                                FullName = e.FirstName + " " + e.LastName,
                                Department = e.Department?.DeptName,
                                Designation = e.Designation?.DesigName
                            }).ToList()
                        });

                    }

                    result.Add(new EntityDesignationHierarchyDto
                    {
                        EntityKey = dept.Id,
                        EntityObject = new
                        {
                            Id =dept.Id,
                            DeptCode = dept.DeptCode,
                            DepartmentName = dept.DepartmentName,
                            ParentId=dept.ParentDepartmentId
                        },
                        RelatedDesignations = designationResults
                    });
                }
            }

            return result;
        }



        // Retirement Chart
        public class RetirementGroupDto
        {
            public object GroupObject { get; set; }
            public string GroupName { get; set; }
            public List<ChildEmployeeDto> ChildrenDetails { get; set; }
            public double PercentageWillBe65In5Years { get; set; }
        }



        public async Task<List<RetirementGroupDto>> GetRetirementInfoByAttributeAsync(string companyId, string attribute)
        {
            var currentDate = DateTime.UtcNow;

            var employees = await _dbContext.Employees
                .Where(e => e.CompanyId == companyId && e.DOB != null)
                .Include(e => e.Designation)
                .Include(e => e.Department)
                .ToListAsync();

            Func<Employee, string> groupKeySelector;
            Func<Employee, string> groupNameSelector;

            switch (attribute.ToLower())
            {
                case "employee":
                    groupKeySelector = e => e.Id;
                    groupNameSelector = e => e.FirstName + " " + e.LastName;
                    break;
                case "department":
                    groupKeySelector = e => e.DepartmentId?.ToString() ?? "Unknown";
                    groupNameSelector = e => e.Department?.DeptName ?? "Unknown";
                    break;
                case "designation":
                    groupKeySelector = e => e.DesignationId?.ToString() ?? "Unknown";
                    groupNameSelector = e => e.Designation?.DesigName ?? "Unknown";
                    break;
                case "floor":
                    groupKeySelector = e => e.FloorId?.ToString() ?? "Unknown";
                    groupNameSelector = e => e.FloorId?.ToString() ?? "Unknown";
                    break;
                case "line":
                    groupKeySelector = e => e.LineId?.ToString() ?? "Unknown";
                    groupNameSelector = e => e.LineId?.ToString() ?? "Unknown";
                    break;
                case "section":
                    groupKeySelector = e => e.SectionId?.ToString() ?? "Unknown";
                    groupNameSelector = e => e.SectionId?.ToString() ?? "Unknown";
                    break;
                default:
                    throw new ArgumentException("Invalid attribute type.");
            }

            var result = new List<RetirementGroupDto>();

            var grouped = employees.GroupBy(groupKeySelector);

            foreach (var group in grouped)
            {
                var firstEmp = group.First();
                var groupName = groupNameSelector(firstEmp);

                object groupObject = attribute.ToLower() switch
                {
                    "employee" => new
                    {
                        firstEmp.Id,
                        FullName = firstEmp.FirstName + " " + firstEmp.LastName,
                        firstEmp.PhotoPath,
                        Designation = firstEmp.Designation?.DesigName,
                        Department = firstEmp.Department?.DeptName,
                        ParentId=firstEmp.ParentEmployeeId
                    },
                    "dept" => new
                    {
                        firstEmp.DepartmentId,
                        DepartmentName = firstEmp.Department?.DeptName ?? "Unknown",
                        PartentId=firstEmp.Department.ParentDepartmentId
                    },
                    "designation" => new
                    {
                        firstEmp.DesignationId,
                        DesignationName = firstEmp.Designation?.DesigName ?? "Unknown",
                        ParentId=firstEmp.Designation.ParentDesignationId
                    },
                    "floor" => new { firstEmp.FloorId },
                    "line" => new { firstEmp.LineId },
                    "section" => new { firstEmp.SectionId },
                    _ => null
                };

                var children = group.Select(e =>
                {
                    var age = (int)((currentDate - e.DOB.Value).TotalDays / 365.25);
                    return new
                    {
                        Employee = e,
                        CurrentAge = age,
                        YearsTo65 = 65 - age
                    };
                }).ToList();

                var countIn1To2 = children.Count(c => c.YearsTo65 > 0 && c.YearsTo65 <= 2);
                var countIn3To5 = children.Count(c => c.YearsTo65 > 2 && c.YearsTo65 <= 5);
                var total = children.Count;

                double percentage65In5Years = total > 0
                    ? Math.Round((double)(countIn1To2 + countIn3To5) / total * 100, 2)
                    : 0;

                result.Add(new RetirementGroupDto
                {
                    GroupObject = groupObject,
                    GroupName = groupName,
                    PercentageWillBe65In5Years = percentage65In5Years,
                    ChildrenDetails = children.Select(c => new ChildEmployeeDto
                    {
                        Id = c.Employee.Id,
                        FullName = c.Employee.FirstName + " " + c.Employee.LastName,
                        CurrentAge = c.CurrentAge,
                        YearsTo65 = c.YearsTo65,
                        Designation = c.Employee.Designation?.DesigName ?? "Unknown",
                        Department = c.Employee.Department?.DeptName ?? "Unknown"
                    }).ToList()
                });
            }

            return result;
        }





    }
}
