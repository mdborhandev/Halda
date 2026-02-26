namespace Halda.DataAccess.Repositories.Interface
{
    public interface IExpenseRepository : IRepository<EmpExpense, string>
    {
        Task<IEnumerable<EmpExpense>> GetAllExpensesAsync(CancellationToken token);
        Task<EmpExpense> GetExpenseByIdAsync(string id, CancellationToken token);
        Task<EmpExpense> CreateExpenseAsync(EmpExpense expense, CancellationToken token);
        Task UpdateExpenseAsync(EmpExpense expense, CancellationToken token);
        Task DeleteExpenseAsync(EmpExpense expense, CancellationToken token);

    }
}