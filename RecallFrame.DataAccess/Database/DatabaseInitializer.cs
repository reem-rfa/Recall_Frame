using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace RecallFrame.DataAccess.Database;

/// <summary>
/// Creates RecallFrameDb on first start with the project's own scripts (Database\000_RunAll.sql),
/// so the app works from Visual Studio (F5), from the exe, or from Launch_RecallFrame.bat.
/// Runs only when the database or one of its tables is missing. Never deletes data:
/// 005_SeedDemoData.sql and any script containing DELETE/TRUNCATE/DROP are refused.
/// </summary>
public static class DatabaseInitializer
{
    public static readonly string[] RequiredTables =
    {
        "ScreenshotSources", "Screenshots", "ProcessingJobs", "Tags",
        "ScreenshotTags", "Collections", "CollectionScreenshots", "ContactMessages"
    };

    private static readonly Regex GoLine = new(@"^[ \t]*GO[ \t]*(?:--[^\r\n]*)?\r?$", RegexOptions.IgnoreCase | RegexOptions.Multiline);
    private static readonly Regex Comment = new(@"--[^\r\n]*");
    private static readonly Regex Destructive = new(@"^\s*(DELETE|TRUNCATE|DROP)\b", RegexOptions.IgnoreCase | RegexOptions.Multiline);
    private static readonly Regex Include = new(@"^\s*:r\s+(.+?)\s*$", RegexOptions.IgnoreCase | RegexOptions.Multiline);

    public static void EnsureCreated(string connectionString, string scriptsDir)
    {
        var target = new SqlConnectionStringBuilder(connectionString);
        if (!string.Equals(target.InitialCatalog, "RecallFrameDb", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException($"App.config must use Database=RecallFrameDb (found '{target.InitialCatalog}').");

        var master = new SqlConnectionStringBuilder(connectionString)
        {
            InitialCatalog = "master",
            ConnectTimeout = Math.Max(target.ConnectTimeout, 60) // LocalDB can take a while on its first start
        };

        using var conn = new SqlConnection(master.ConnectionString);
        conn.Open(); // (localdb)\MSSQLLocalDB is created/started automatically by this call

        if (MissingTables(conn).Count == 0) return; // already initialized: touch nothing

        foreach (string file in ScriptsFromRunAll(scriptsDir))
            foreach (string batch in GoLine.Split(File.ReadAllText(file)))
                if (Comment.Replace(batch, "").Trim().Length > 0)
                {
                    using var cmd = new SqlCommand(batch, conn) { CommandTimeout = 300 };
                    cmd.ExecuteNonQuery();
                }

        var missing = MissingTables(conn);
        if (missing.Count > 0)
            throw new InvalidOperationException("Database scripts ran, but these tables are still missing: " + string.Join(", ", missing));
    }

    private static List<string> MissingTables(SqlConnection conn)
    {
        using (var exists = new SqlCommand("SELECT DB_ID(N'RecallFrameDb')", conn))
            if (exists.ExecuteScalar() is null or DBNull) return RequiredTables.ToList();

        // Separate batch: a 3-part name to a database that doesn't exist fails at compile time.
        using var cmd = new SqlCommand("SELECT name FROM RecallFrameDb.sys.tables WHERE schema_id = 1", conn);
        var existing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        using (var r = cmd.ExecuteReader())
            while (r.Read()) existing.Add(r.GetString(0));
        return RequiredTables.Where(t => !existing.Contains(t)).ToList();
    }

    // Same file list sqlcmd would run: the :r lines of 000_RunAll.sql, in order.
    private static IEnumerable<string> ScriptsFromRunAll(string scriptsDir)
    {
        string runAll = Path.Combine(scriptsDir, "000_RunAll.sql");
        if (!File.Exists(runAll))
            throw new FileNotFoundException("Database scripts not found next to the app. Rebuild the solution.", runAll);

        var files = Include.Matches(File.ReadAllText(runAll))
            .Select(m => Path.Combine(scriptsDir, Path.GetFileName(m.Groups[1].Value.Trim('"').Replace("$(ScriptsDir)", ""))))
            .ToList();

        foreach (string f in files)
        {
            string name = Path.GetFileName(f);
            if (name.StartsWith("005", StringComparison.Ordinal))
                throw new InvalidOperationException("Refusing to run demo-data script " + name);
            if (!File.Exists(f))
                throw new FileNotFoundException("Database script missing: " + name, f);
            if (Destructive.IsMatch(Comment.Replace(File.ReadAllText(f), "")))
                throw new InvalidOperationException("Refusing to run " + name + ": it contains DELETE/TRUNCATE/DROP.");
        }
        return files;
    }
}
