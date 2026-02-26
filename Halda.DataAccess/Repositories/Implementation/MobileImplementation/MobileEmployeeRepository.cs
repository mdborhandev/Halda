//using Halda.Core.DTO.MobileDTO;
//using Halda.Core.Models.Onboarding;
//using Halda.DataAccess.Repositories.Interface;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Halda.DataAccess.Repositories.Implementation.MobileImplementation
//{
//    public class MobileEmployeeRepository : IEmployeeRepository
//    {
//        private readonly AppDbContext _context;

//        public MobileEmployeeRepository(AppDbContext context)
//        {
//            _context = context;
//        }

//        public IQueryable<Employee> GetAll() => _context.Employees;

//        public async Task<Employee> GetByIdAsync(Guid id) =>
//            await _context.Employees.Include(e => e.Designation)
//                                    .Include(e => e.Department)
//                                    .FirstOrDefaultAsync(e => e.Id == id);

//        public async Task AddAsync(Employee entity)
//        {
//            await _context.Employees.AddAsync(entity);
//        }

//        public void Update(Employee entity)
//        {
//            _context.Employees.Update(entity);
//        }

//        public void Delete(Employee entity)
//        {
//            _context.Employees.Remove(entity);
//        }

//        public async Task<List<MemberDto>> GetPagedEmployeesAsync(int pageNo, int pageSize)
//        {
//            return await _context.Employees
//                .Include(e => e.Designation)
//                .Include(e => e.Department)
//                .Skip((pageNo - 1) * pageSize)
//                .Take(pageSize)
//                .Select(e => new MemberDto
//                {
//                    Id = e.Id,
//                    Name = e.Name,
//                    ImageUrl = e.ImageUrl,
//                    Image64 = null, // Placeholder for base64 image conversion
//                    Designation = e.Designation.Name,
//                    Department = e.Department.Name,
//                    Email = e.Email,
//                    Phone = e.Phone,
//                    IsFollowing = e.IsFollowing
//                })
//                .ToListAsync();
//        }
//    }

//}
