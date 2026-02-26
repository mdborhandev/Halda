using Npgsql;

namespace Halda.DataAccess.Persistence
{
    //public class SqlConnectionFactory
    //{
    //    private readonly string connectionstring;

    //    public SqlConnectionFactory(string connectionstring)
    //    {
    //        this.connectionstring = connectionstring;
    //    }
    //    public SqlConnection Create()
    //    {
    //        return new SqlConnection(connectionstring);
    //    }
    //}

    public class PSqlConnectionFactory
    {
        private readonly string connectionstring;

        public PSqlConnectionFactory(string connectionstring)
        {
            this.connectionstring = connectionstring;
        }
        public NpgsqlConnection Create()
        {
            return new NpgsqlConnection(connectionstring);
        }
    }
}
