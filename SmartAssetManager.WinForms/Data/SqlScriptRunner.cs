using Microsoft.Data.SqlClient;

namespace SmartAssetManager.WinForms.Data;

internal static class SqlScriptRunner
{
    public static void ExecuteScript(SqlConnection connection, string script)
    {
        foreach (var commandText in SplitCommands(script))
        {
            if (string.IsNullOrWhiteSpace(commandText))
            {
                continue;
            }

            using var command = new SqlCommand(commandText, connection);
            command.CommandTimeout = 120;
            command.ExecuteNonQuery();
        }
    }

    private static IEnumerable<string> SplitCommands(string script)
    {
        using var reader = new StringReader(script);
        var currentBatch = new List<string>();

        while (reader.ReadLine() is { } line)
        {
            if (line.Trim().Equals("GO", StringComparison.OrdinalIgnoreCase))
            {
                yield return string.Join(Environment.NewLine, currentBatch);
                currentBatch.Clear();
                continue;
            }

            currentBatch.Add(line);
        }

        if (currentBatch.Count > 0)
        {
            yield return string.Join(Environment.NewLine, currentBatch);
        }
    }
}
