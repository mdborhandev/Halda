
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation

{
    public class ExpenseRepository : BaseRepository<EmpExpense, string>, IExpenseRepository
    {
        public ExpenseRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<IEnumerable<EmpExpense>> GetAllExpensesAsync(CancellationToken token)
        {
            return await _dbContext.EmpExpenses.ToListAsync(token);
        }

        public async Task<EmpExpense> GetExpenseByIdAsync(string id, CancellationToken token)
        {
            if (string.IsNullOrEmpty(id))
            {
                throw new ArgumentNullException(nameof(id));
            }

            return await _dbContext.EmpExpenses.FirstOrDefaultAsync(e => e.Id == id, token);
        }

        public async Task<EmpExpense> CreateExpenseAsync(EmpExpense expense, CancellationToken token)
        {
            expense.DateAdded = DateTime.UtcNow;
            expense.IsDelete = false;

            await _dbContext.EmpExpenses.AddAsync(expense, token);
            await _dbContext.SaveChangesAsync(token);

            return expense;
        }

        public async Task UpdateExpenseAsync(EmpExpense expense, CancellationToken token)
        {
            if (expense == null)
            {
                throw new ArgumentNullException(nameof(expense));
            }

            _dbContext.EmpExpenses.Update(expense);
            await _dbContext.SaveChangesAsync(token);
        }

        public async Task DeleteExpenseAsync(EmpExpense expense, CancellationToken token)
        {
            if (expense == null)
            {
                throw new ArgumentNullException(nameof(expense));
            }

            _dbContext.EmpExpenses.Remove(expense);
            await _dbContext.SaveChangesAsync(token);
        }
    }

}