using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;

namespace Soenneker.Extensions.Arrays.Strings;

/// <summary>
/// Provides search and command-line parsing extensions for string arrays.
/// </summary>
public static class StringArrayExtension
{
    /// <summary>
    /// Determines whether any element in the specified array contains the given substring, using the specified string
    /// comparison option.
    /// </summary>
    /// <remarks>If the array is empty, or if all elements are null, the method returns false. The search uses
    /// the specified StringComparison option for each element.</remarks>
    /// <param name="arr">The array of strings to search. Elements may be null.</param>
    /// <param name="part">The substring to seek within each array element. Cannot be null.</param>
    /// <param name="comparison">One of the enumeration values that specifies the rules for the search, such as case sensitivity and culture.</param>
    /// <returns>true if at least one non-null element in the array contains the specified substring; otherwise, false.</returns>
    [Pure, MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool ContainsAPart(this string[] arr, string part, StringComparison comparison)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            string? current = arr[i];

            if (current is not null && current.IndexOf(part, comparison) >= 0)
                return true;
        }

        return false;
    }

    /// <summary>
    /// Parses an array of command-line arguments into a dictionary of key-value pairs.
    /// </summary>
    /// <remarks>Arguments that do not start with '--' are ignored. If an argument is provided without a
    /// value, it will be stored with an empty string as its value. Keys are compared using case-insensitive ordinal
    /// comparison.</remarks>
    /// <param name="args">An array of command-line arguments to parse. Each argument should be in the format '--key=value' or '--key
    /// value'.</param>
    /// <returns>A dictionary containing the parsed key-value pairs, where each key is the argument name (including the leading
    /// dashes) and each value is the corresponding argument value. Arguments without a value are assigned an empty
    /// string.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="args"/> is null.</exception>
    [Pure]
    public static Dictionary<string, string> ParseArguments(this string[] args)
    {
        if (args is null)
            throw new ArgumentNullException(nameof(args));

        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var lookup = map.GetAlternateLookup<ReadOnlySpan<char>>();
        int end = args.Length;
        for (int i = 0; i < end; i++)
        {
            string token = args[i];
            if (!IsOption(token))
                continue;

            int eq = token.IndexOf('=');
            if (eq > 2)
            {
                // Preserve the original key spelling while skipping superseded values.
                ReadOnlySpan<char> key = token.AsSpan(0, eq);
                while (i + 1 < end && SameKey(args[i + 1], key))
                    i++;
            }

            if (map.Count == 0 && end - i > 3)
            {
                // A trailing positional token can be consumed as a value, but never starts an option.
                while (end > i + 1 && !IsOption(args[end - 1]))
                    end--;

                map.EnsureCapacity(EstimateCapacity(args.AsSpan(i, end - i)));
            }

            if (eq > 2)
                lookup[token.AsSpan(0, eq)] = args[i][(eq + 1)..];
            else if (i + 1 < args.Length && !args[i + 1].StartsWith("--", StringComparison.Ordinal))
                map[token] = args[++i];
            else
                map[token] = string.Empty;
        }

        return map;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool SameKey(string token, ReadOnlySpan<char> key) =>
        token.Length > key.Length && token[key.Length] == '=' &&
        (token[key.Length - 1] | 0x20) == (key[^1] | 0x20) && token.AsSpan(0, key.Length).Equals(key, StringComparison.OrdinalIgnoreCase);

    private static int EstimateCapacity(ReadOnlySpan<string> tokens)
    {
        if (tokens.Length <= 3 || !IsOption(tokens[1]))
            return (tokens.Length + 1) / 2;

        // Consecutive flags use a token each. A mix of flags and pairs needs a count.
        if (IsOption(tokens[2]))
            return tokens.Length;

        int count = 2;
        for (int i = 3; i < tokens.Length; i++)
        {
            if (IsOption(tokens[i]))
                count++;
        }
        return count;
    }

    private static bool IsOption(string token) => token.Length >= 3 && token.StartsWith("--", StringComparison.Ordinal);
}
