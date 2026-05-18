using System.Data;
using Microsoft.Data.SqlClient;
using SmartAssetManager.WinForms.Data;

namespace SmartAssetManager.WinForms.Services;

internal abstract class DbServiceBase
{
    private readonly DbConnectionFactory _connectionFactory;

    protected DbServiceBase(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    protected DataTable GetDataTable(string sql, params SqlParameter[] parameters)
    {
        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        AddParameters(command, parameters);
        using var adapter = new SqlDataAdapter(command);
        var table = new DataTable();
        adapter.Fill(table);
        return table;
    }

    protected int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        using var command = new SqlCommand(sql, connection);
        AddParameters(command, parameters);
        return command.ExecuteNonQuery();
    }

    protected object? ExecuteScalar(string sql, params SqlParameter[] parameters)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        using var command = new SqlCommand(sql, connection);
        AddParameters(command, parameters);
        return command.ExecuteScalar();
    }

    protected SqlConnection CreateOpenConnection()
    {
        var connection = _connectionFactory.CreateConnection();
        connection.Open();
        return connection;
    }

    protected static SqlParameter Parameter(string name, object? value)
    {
        return new SqlParameter(name, value ?? DBNull.Value);
    }

    protected static void AddParameters(SqlCommand command, IEnumerable<SqlParameter> parameters)
    {
        foreach (var parameter in parameters)
        {
            command.Parameters.Add(parameter);
        }
    }
}
