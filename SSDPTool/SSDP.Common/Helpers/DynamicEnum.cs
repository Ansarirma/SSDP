using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Text.RegularExpressions;

namespace SSDP.Common.Helpers;

/// <summary>
/// Represents a single member of a DynamicEnum, containing a value and a description.
/// </summary>
public class DynamicEnumItem
{
    public int Value { get; }
    public string Description { get; }

    public DynamicEnumItem(int value, string description)
    {
        Value = value;
        Description = description;
    }

    /// <summary>
    /// Allows the item to be treated as an integer (e.g., int id = MyEnum.Dashboard)
    /// </summary>
    public static implicit operator int(DynamicEnumItem item) => item.Value;

    public override string ToString() => Description;
}

public static class DynamicEnum
{
    /// <summary>
    /// Creates a dynamic object that behaves like an enum, populated from a collection of data at runtime.
    /// Access values using: myEnum.MemberName or myEnum.MemberName.Description
    /// </summary>
    /// <typeparam name="T">The type of the source data.</typeparam>
    /// <param name="data">The collection of data to convert.</param>
    /// <param name="keySelector">Function to select the name for the enum member.</param>
    /// <param name="valueSelector">Function to select the integer value for the enum member.</param>
    /// <returns>A dynamic object with properties corresponding to the keys.</returns>
    public static dynamic Create<T>(
        IEnumerable<T> data,
        Func<T, string> keySelector,
        Func<T, int> valueSelector)
    {
        return Create(data, keySelector, valueSelector, keySelector); // Fallback description to key name
    }

    /// <summary>
    /// Creates a dynamic object that behaves like an enum, populated from a collection of data at runtime.
    /// Access values using: myEnum.MemberName or myEnum.MemberName.Description
    /// </summary>
    /// <typeparam name="T">The type of the source data.</typeparam>
    /// <param name="data">The collection of data to convert.</param>
    /// <param name="keySelector">Function to select the name for the enum member.</param>
    /// <param name="valueSelector">Function to select the integer value for the enum member.</param>
    /// <param name="descriptionSelector">Function to select the description for the enum member.</param>
    /// <returns>A dynamic object with properties corresponding to the keys.</returns>
    public static dynamic Create<T>(
        IEnumerable<T> data,
        Func<T, string> keySelector,
        Func<T, int> valueSelector,
        Func<T, string> descriptionSelector)
    {
        var expando = new ExpandoObject();
        var expandoDict = (IDictionary<string, object?>)expando;

        foreach (var item in data)
        {
            var rawKey = keySelector(item);
            var value = valueSelector(item);
            var description = descriptionSelector(item);
            
            var sanitizedKey = SanitizeKey(rawKey);
            
            // If key already exists, skip or handle collision
            if (!string.IsNullOrEmpty(sanitizedKey) && !expandoDict.ContainsKey(sanitizedKey))
            {
                expandoDict[sanitizedKey] = new DynamicEnumItem(value, description);
            }
        }

        return expando;
    }

    private static string SanitizeKey(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return "Unknown";

        // Remove invalid characters and replace spaces/hyphens with underscores
        var sanitized = Regex.Replace(input, @"[^a-zA-Z0-9_]", "_");
        
        // Ensure it starts with a letter or underscore
        if (char.IsDigit(sanitized[0]))
        {
            sanitized = "_" + sanitized;
        }

        // Remove multiple consecutive underscores
        sanitized = Regex.Replace(sanitized, @"_+", "_");

        return sanitized.Trim('_');
    }
}
