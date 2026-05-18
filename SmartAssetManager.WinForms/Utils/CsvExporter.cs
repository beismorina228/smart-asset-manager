using System.Data;
using System.Text;

namespace SmartAssetManager.WinForms.Utils;

internal static class CsvExporter
{
    public static void ExportDataTable(DataTable table, string filePath)
    {
        var builder = new StringBuilder();
        var headers = table.Columns.Cast<DataColumn>().Select(column => EscapeValue(column.ColumnName));
        builder.AppendLine(string.Join(",", headers));

        foreach (DataRow row in table.Rows)
        {
            var cells = table.Columns.Cast<DataColumn>().Select(column => EscapeValue(row[column]?.ToString() ?? string.Empty));
            builder.AppendLine(string.Join(",", cells));
        }

        File.WriteAllText(filePath, builder.ToString(), Encoding.UTF8);
    }

    private static string EscapeValue(string value)
    {
        if (value.Contains('"') || value.Contains(',') || value.Contains('\n'))
        {
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }

        return value;
    }
}
