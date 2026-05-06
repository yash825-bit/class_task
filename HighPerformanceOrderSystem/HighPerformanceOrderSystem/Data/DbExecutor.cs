using Microsoft.Data.SqlClient;

namespace HighPerformanceOrderSystem.Data;

public interface IDbExecutor : IDisposable
{
    Task<int> ExecuteAsync(string sql, params SqlParameter[] p);
    Task<T?> QueryOneAsync<T>(string sql, Func<SqlDataReader, T> map, params SqlParameter[] p);
}

public class SqlDbExecutor : IDbExecutor
{
    private readonly string _cs;
    private SqlConnection? _conn;

    public SqlDbExecutor(string cs) => _cs = cs;

    private SqlConnection Conn
    {
        get
        {
            if (_conn?.State != System.Data.ConnectionState.Open)
            {
                _conn?.Dispose();
                _conn = new SqlConnection(_cs);
                _conn.Open();
            }
            return _conn;
        }
    }

    public async Task<int> ExecuteAsync(string sql, params SqlParameter[] p)
    {
        using var cmd = new SqlCommand(sql, Conn);
        cmd.Parameters.AddRange(p);
        return await cmd.ExecuteNonQueryAsync();
    }

    public async Task<T?> QueryOneAsync<T>(string sql, Func<SqlDataReader, T> map, params SqlParameter[] p)
    {
        using var cmd = new SqlCommand(sql, Conn);
        cmd.Parameters.AddRange(p);
        using var r = await cmd.ExecuteReaderAsync();
        return await r.ReadAsync() ? map(r) : default;
    }

    public void Dispose() => _conn?.Dispose();
}
