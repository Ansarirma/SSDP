using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;

namespace SSDP.Common.Helpers;

public static class ExcelUtils
{
    /// <summary>
    /// Converts a list of objects to an Excel file (XLSX) in byte array format.
    /// </summary>
    /// <typeparam name="T">The type of objects in the list.</typeparam>
    /// <param name="data">The list of data to export.</param>
    /// <param name="sheetName">The name of the worksheet.</param>
    /// <returns>A byte array representing the Excel file.</returns>
    public static byte[] ExportToExcel<T>(IEnumerable<T> data, string sheetName = "Sheet1")
    {
        using (var workbook = new XLWorkbook())
        {
            var worksheet = workbook.Worksheets.Add(sheetName);
            
            // Insert data as a table starting from cell A1
            var table = worksheet.Cell(1, 1).InsertTable(data);
            
            // Auto-adjust column widths
            worksheet.Columns().AdjustToContents();

            using (var stream = new MemoryStream())
            {
                workbook.SaveAs(stream);
                return stream.ToArray();
            }
        }
    }

    /// <summary>
    /// Generates an Excel template (headers only) from a class type.
    /// </summary>
    /// <typeparam name="T">The class type to derive headers from.</typeparam>
    /// <param name="sheetName">The name of the worksheet.</param>
    /// <returns>A byte array representing the Excel template.</returns>
    public static byte[] GenerateTemplate<T>(string sheetName = "Template")
    {
        var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
        var headers = new List<string>();

        foreach (var property in properties)
        {
            var displayNameAttribute = property.GetCustomAttribute<DisplayNameAttribute>();
            headers.Add(displayNameAttribute?.DisplayName ?? property.Name);
        }

        return GenerateTemplate(headers, sheetName);
    }

    /// <summary>
    /// Generates an Excel template (headers only) from a list of header names.
    /// </summary>
    /// <param name="headers">The list of column headers.</param>
    /// <param name="sheetName">The name of the worksheet.</param>
    /// <returns>A byte array representing the Excel template.</returns>
    public static byte[] GenerateTemplate(IEnumerable<string> headers, string sheetName = "Template")
    {
        using (var workbook = new XLWorkbook())
        {
            var worksheet = workbook.Worksheets.Add(sheetName);
            int columnIndex = 1;

            foreach (var header in headers)
            {
                var cell = worksheet.Cell(1, columnIndex++);
                cell.Value = header;

                // Apply styling to headers
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#E0E0E0");
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            }

            // Auto-adjust column widths
            worksheet.Columns().AdjustToContents();

            using (var stream = new MemoryStream())
            {
                workbook.SaveAs(stream);
                return stream.ToArray();
            }
        }
    }

    /// <summary>
    /// Reads an Excel file (XLSX) and maps it to a list of objects.
    /// </summary>
    /// <typeparam name="T">The type of objects to create.</typeparam>
    /// <param name="fileContent">The byte array of the Excel file.</param>
    /// <param name="sheetName">The name of the worksheet to read. Defaults to the first worksheet.</param>
    /// <returns>A list of objects populated from the Excel data.</returns>
    public static List<T> ImportFromExcel<T>(byte[] fileContent, string? sheetName = null) where T : new()
    {
        var result = new List<T>();

        using (var stream = new MemoryStream(fileContent))
        using (var workbook = new XLWorkbook(stream))
        {
            var worksheet = string.IsNullOrEmpty(sheetName) ? workbook.Worksheet(1) : workbook.Worksheet(sheetName);
            var range = worksheet.RangeUsed();
            if (range == null) return result;
            var rows = range.RowsUsed();
            
            if (!rows.Any()) return result;

            var headerRow = rows.First();
            var dataRows = rows.Skip(1);

            // Map Column Index to PropertyInfo
            var propertyMap = new Dictionary<int, PropertyInfo>();
            var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            var lastCell = headerRow.LastCellUsed();
            if (lastCell == null) return result;

            for (int col = 1; col <= lastCell.Address.ColumnNumber; col++)
            {
                var headerText = headerRow.Cell(col).GetString().Trim();
                if (string.IsNullOrEmpty(headerText)) continue;

                var property = properties.FirstOrDefault(p => 
                    string.Equals(p.Name, headerText, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(p.GetCustomAttribute<DisplayNameAttribute>()?.DisplayName, headerText, StringComparison.OrdinalIgnoreCase));

                if (property != null && property.CanWrite)
                {
                    propertyMap[col] = property;
                }
            }

            foreach (var row in dataRows)
            {
                var item = new T();
                bool hasData = false;

                foreach (var entry in propertyMap)
                {
                    var cell = row.Cell(entry.Key);
                    if (cell.IsEmpty()) continue;

                    try
                    {
                        var targetType = Nullable.GetUnderlyingType(entry.Value.PropertyType) ?? entry.Value.PropertyType;
                        object? convertedValue = null;

                        if (targetType == typeof(string))
                        {
                            convertedValue = cell.GetString();
                        }
                        else if (targetType == typeof(int))
                        {
                            convertedValue = (int)cell.GetDouble();
                        }
                        else if (targetType == typeof(long))
                        {
                            convertedValue = (long)cell.GetDouble();
                        }
                        else if (targetType == typeof(double))
                        {
                            convertedValue = cell.GetDouble();
                        }
                        else if (targetType == typeof(decimal))
                        {
                            convertedValue = (decimal)cell.GetDouble();
                        }
                        else if (targetType == typeof(DateTime))
                        {
                            convertedValue = cell.GetDateTime();
                        }
                        else if (targetType == typeof(bool))
                        {
                            convertedValue = cell.GetBoolean();
                        }
                        else if (targetType == typeof(Guid))
                        {
                            convertedValue = Guid.Parse(cell.GetString());
                        }

                        if (convertedValue != null)
                        {
                            entry.Value.SetValue(item, convertedValue);
                            hasData = true;
                        }
                    }
                    catch
                    {
                        // Skip if conversion fails for a specific cell
                    }
                }

                if (hasData)
                {
                    result.Add(item);
                }
            }
        }

        return result;
    }
}
