using Halda.Core.DTO.Payroll;
using Halda.Core.Models.Payroll;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class EmpSalCalculationRepository : BaseRepository<Emp_Sal_Calculation, string>, IEmpSalCalculationRepository
    {
        public EmpSalCalculationRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        public async Task<Dictionary<string, double>> CalculateEmployeeSalaryAsync(
        string employeeId,
        double baseValue,
        List<ComponentCalculation> components,
        List<FixedComponent> fixedComponents,
        string companyId)
        {
            {
                var id = Guid.NewGuid().ToString();
                await using var transaction = await _dbContext.Database.BeginTransactionAsync();
                try
                {
                    // Insert initial values
                    var fixedColumnsStr = string.Join(", ", fixedComponents.Select(f => f.Column.ToLower()));
                    var fixedValuesStr = string.Join(", ", fixedComponents.Select(f => "@" + f.Column));

                    var insertQuery = $"""
                    INSERT INTO emp_sal_calculations (
                        id, 
                        employeeid, 
                        base, 
                        isactive, 
                        effectivedate,
                        companyid,
                        isdelete
                        {(fixedComponents.Any() ? ", " + fixedColumnsStr : "")}
                    ) 
                    VALUES (
                        @Id, 
                        @EmployeeId, 
                        @Base, 
                        true, 
                        CURRENT_TIMESTAMP,
                        @CompanyId,
                        false
                        {(fixedComponents.Any() ? ", " + fixedValuesStr : "")}
                    )
                    """;

                    var parameters = new List<NpgsqlParameter>
                {
                    new("@Id", id),
                    new("@EmployeeId", employeeId),
                    new("@Base", baseValue),
                    new("@CompanyId", companyId)
                };

                    parameters.AddRange(fixedComponents.Select(f => new NpgsqlParameter("@" + f.Column, f.Value)));

                    await _dbContext.Database.ExecuteSqlRawAsync(insertQuery, parameters);

                    // Sort components by dependency
                    var sortedComponents = SortComponentsByDependency(components);

                    // Perform updates in multiple passes
                    foreach (var comp in sortedComponents)
                    {
                        var formula = comp.ColumnFormula.Replace("base", "source.base");
                        formula = sortedComponents.Aggregate(
                            formula,
                            (current, otherComp) =>
                                current.Replace(otherComp.Column.ToLower(), $"t.{otherComp.Column.ToLower()}")
                        );

                        var updateQuery = $"""
                                            UPDATE emp_sal_calculations t
                                            SET {comp.Column.ToLower()} = {formula}
                                            FROM (
                                                SELECT id, base
                                                FROM emp_sal_calculations
                                                WHERE id = @Id
                                            ) AS source
                                            WHERE t.id = source.id
                                            """;

                        await _dbContext.Database.ExecuteSqlRawAsync(
                            updateQuery,
                            new NpgsqlParameter("@Id", id)
                        );
                    }

                    // Fetch and return results
                    var selectQuery = $"""
                                        SELECT * FROM emp_sal_calculations 
                                        WHERE id = @Id
                                        """;
                    var result = await _dbContext.emp_Sal_Calculations
                        .FromSqlRaw(selectQuery, new NpgsqlParameter("@Id", id))
                        .FirstOrDefaultAsync();

                    if (result == null)
                        throw new Exception("Failed to retrieve calculation results");

                    var response = new Dictionary<string, double>();

                    foreach (var comp in fixedComponents)
                    {
                        response[comp.Column] = comp.Value;
                    }

                    foreach (var comp in components)
                    {
                        var propertyName = comp.Column.ToLower();
                        var propertyInfo = typeof(Emp_Sal_Calculation)
                            .GetProperties()
                            .FirstOrDefault(p => p.Name.ToLower() == propertyName);
                        if (propertyInfo != null)
                        {
                            response[comp.Column] = (double)propertyInfo.GetValue(result);
                        }
                    }

                    var deleteQuery = "DELETE FROM emp_sal_calculations WHERE id = @Id";
                    await _dbContext.Database.ExecuteSqlRawAsync(deleteQuery, new NpgsqlParameter("@Id", id));

                    await transaction.CommitAsync();
                    return response;
                }
                catch (Exception)
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
        }

        private List<ComponentCalculation> SortComponentsByDependency(List<ComponentCalculation> components)
        {
            // Build dependency graph
            var dependencies = components.ToDictionary(
                c => c.Column.ToLower(),
                c => components
                    .Where(dep => c.ColumnFormula.Contains(dep.Column, StringComparison.OrdinalIgnoreCase))
                    .Select(dep => dep.Column.ToLower())
                    .ToList()
            );

            var sortedComponents = new List<ComponentCalculation>();
            var visited = new HashSet<string>();
            var tempVisited = new HashSet<string>();

            void Visit(string componentName)
            {
                if (tempVisited.Contains(componentName))
                    throw new Exception($"Circular dependency detected for component '{componentName}'.");

                if (!visited.Contains(componentName))
                {
                    tempVisited.Add(componentName);
                    foreach (var dep in dependencies[componentName])
                    {
                        Visit(dep);
                    }
                    tempVisited.Remove(componentName);
                    visited.Add(componentName);

                    var component = components.First(c => c.Column.ToLower() == componentName);
                    sortedComponents.Add(component);
                }
            }

            foreach (var component in components)
            {
                Visit(component.Column.ToLower());
            }

            return sortedComponents;
        }



    }
}
