namespace Halda.DataAccess.Repositories.RawQueryHelper
{
    public interface IRawQueryHelper
    {
        Task<IEnumerable<T>> QueryAsync<T>(string sql, object? parameters = null, CancellationToken cancellationToken = default);
        Task<T> QuerySingleAsync<T>(string sql, object? parameters = null);
        Task<int> ExecuteAsync(string sql, object? parameters = null);
        Task<T> ExecuteScalarAsync<T>(string sql, object? parameters = null);
    }
}
