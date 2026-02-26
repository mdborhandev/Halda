using Dapper;
using Halda.DataAccess.Persistence;
using System.Data;

namespace Halda.DataAccess.Repositories.RawQueryHelper
{
    public class RawQueryHelper : IRawQueryHelper, IAsyncDisposable
    {
        private readonly IDbConnection _connection;
        private readonly PSqlConnectionFactory _connectionFactory;
        private int _commandTimeout = 1200;

        public RawQueryHelper(PSqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
            _connection = _connectionFactory.Create();
        }
        public void SetCommandTimeout(int timeoutSeconds)
        {
            _commandTimeout = timeoutSeconds;
        }
        public async Task<IEnumerable<T>> QueryAsync<T>(string sql, object? parameters = null, CancellationToken cancellationToken = default)
        {
            var data = await _connection.QueryAsync<T>(sql, parameters, commandTimeout: _commandTimeout);
            ClosedSqlConnection();
            return data;
        }

        private void ClosedSqlConnection()
        {
            _connection.Close();
        }

        public async Task<T> QuerySingleAsync<T>(string sql, object? parameters = null)
        {
            return await _connection.QuerySingleOrDefaultAsync<T>(sql, parameters);
        }

        public async Task<int> ExecuteAsync(string sql, object? parameters = null)
        {
            return await _connection.ExecuteAsync(sql, parameters);
        }

        public async Task<T> ExecuteScalarAsync<T>(string sql, object? parameters = null)
        {
            return await _connection.ExecuteScalarAsync<T>(sql, parameters);
        }


        public async ValueTask DisposeAsync()
        {
            if (_connection.State == ConnectionState.Open)
            {
                if (_connection is IAsyncDisposable asyncDisposable)
                {
                    await asyncDisposable.DisposeAsync();
                }
                else
                {
                    _connection.Dispose();
                }
            }
        }
    }
}
