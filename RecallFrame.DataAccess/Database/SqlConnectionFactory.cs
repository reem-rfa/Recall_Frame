using Microsoft.Data.SqlClient;

namespace RecallFrame.DataAccess.Database;

public static class SqlConnectionFactory
{
    private static string? _connectionString;

    // يُستدعى مرة واحدة من Program.cs بقيمة App.config (المصدر الوحيد للإعداد).
    public static void Initialize(string connectionString) => _connectionString = connectionString;

    public static SqlConnection CreateConnection() =>
        new(_connectionString ?? throw new InvalidOperationException(
            "SqlConnectionFactory.Initialize(...) لم يُستدعَ. راجعي Program.cs."));
}
