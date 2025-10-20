using System;
using System.Collections.Generic;
using System.Linq;
using VL.Core.CompilerServices;
using VL.Lib.Collections;

// The enum type - represents individual enum values
[Serializable]
public class StringEnum : DynamicEnumBase<StringEnum, StringEnumDefinition>
{
    public StringEnum(string value) : base(value)
    {
    }

    [CreateDefault]
    public static StringEnum CreateDefault()
    {
        return CreateDefaultBase();
    }
}

// The enum definition - manages the collection of available entries
public class StringEnumDefinition : ManualDynamicEnumDefinitionBase<StringEnumDefinition>
{
    // Dictionary to hold the enum entries
    private readonly Dictionary<string, object> _entries = new Dictionary<string, object>();

    // Required override - returns the entries dictionary
    protected override IReadOnlyDictionary<string, object> GetEntries()
    {
        return _entries;
    }

    // Add a single string entry
    public void AddEntry(string entry)
    {
        if (!string.IsNullOrEmpty(entry) && !_entries.ContainsKey(entry))
        {
            _entries[entry] = null; // Value can be null for string-based enums
        }
    }

    // Remove a single entry
    public void RemoveEntry(string entry)
    {
        _entries.Remove(entry);
    }

    // Set all entries from a collection of strings
    public void SetEntries(IEnumerable<string> entries)
    {
        _entries.Clear();
        if (entries != null)
        {
            foreach (var entry in entries.Where(e => !string.IsNullOrEmpty(e)))
            {
                _entries[entry] = null;
            }
        }
    }

    // Clear all entries
    public void ClearEntries()
    {
        _entries.Clear();
    }

    // Get current entries as strings
    public IEnumerable<string> GetCurrentEntries()
    {
        return _entries.Keys;
    }

    // Check if entry exists
    public bool ContainsEntry(string entry)
    {
        return _entries.ContainsKey(entry);
    }
}

// Helper operations for VL nodes
public static class StringEnumOperations
{
    // Get the singleton instance
    private static StringEnumDefinition Definition => StringEnumDefinition.Instance;

    // Add entry from string
    public static void AddStringEntry(string entry)
    {
        Definition.AddEntry(entry);
    }

    // Remove entry
    public static void RemoveStringEntry(string entry)
    {
        Definition.RemoveEntry(entry);
    }

    // Set all entries from collection of strings
    public static void SetStringEntries(IEnumerable<string> entries)
    {
        Definition.SetEntries(entries);
    }

    // Clear all entries
    public static void ClearStringEntries()
    {
        Definition.ClearEntries();
    }

    // Get current entries
    public static IEnumerable<string> GetStringEntries()
    {
        return Definition.GetCurrentEntries();
    }

    // Create enum from string
    public static StringEnum FromString(string value)
    {
        return new StringEnum(value);
    }

    // Convert enum to string
    public static string EnumToString(StringEnum enumValue)
    {
        return enumValue?.ToString() ?? "";
    }

    // Check if entry exists
    public static bool ContainsStringEntry(string entry)
    {
        return Definition.ContainsEntry(entry);
    }

    // Demo operation that uses the enum as input
    public static string EnumDemo(StringEnum entry)
    {
        return $"Selected: {entry}";
    }
}