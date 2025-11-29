using RoomixOS.Application.Hotels.Request;

namespace RoomixOS.Application.Hotels.Helpers;

/// <summary>
/// Helper class for generating room numbers from patterns
/// </summary>
public static class RoomNumberPatternGenerator
{
    /// <summary>
    /// Generates a list of room numbers from a pattern definition
    /// </summary>
    /// <param name="pattern">Room number pattern</param>
    /// <returns>List of generated room numbers</returns>
    public static List<string> GenerateRoomNumbers(RoomNumberPattern pattern)
    {
        var roomNumbers = new List<string>();

        if (pattern.Format == RoomNumberPatternFormat.Numeric)
        {
            // Numeric pattern: Prefix + Start-End
            // Example: Prefix="1", Start=1, End=50 -> "101", "102", ..., "150"
            for (int i = pattern.Start; i <= pattern.End; i++)
            {
                roomNumbers.Add($"{pattern.Prefix}{i}");
            }
        }
        else // Alphanumeric
        {
            // Alphanumeric pattern: Prefix + Suffix + Letter sequence
            // Example: Prefix="2", Suffix="A", Start=1, End=26 -> "2A", "2B", ..., "2Z"
            // If End > 26, continue with next letter: "2AA", "2AB", etc.
            
            var baseSuffix = pattern.Suffix ?? "A";
            var baseChar = baseSuffix.Length > 0 ? baseSuffix[0] : 'A';
            var currentValue = pattern.Start;
            var endValue = pattern.End;

            while (currentValue <= endValue)
            {
                var letterIndex = currentValue - 1; // Convert to 0-based index (Start=1 -> index=0)
                var letter = GetLetterFromIndex(letterIndex, baseChar);
                roomNumbers.Add($"{pattern.Prefix}{letter}");

                currentValue++;
            }
        }

        return roomNumbers;
    }

    /// <summary>
    /// Gets a letter sequence from an index for alphanumeric patterns
    /// </summary>
    /// <param name="index">0-based index</param>
    /// <param name="baseChar">Base character to start from (e.g., 'A')</param>
    /// <returns>Letter sequence (e.g., "A", "B", ..., "Z", "AA", "AB", etc.)</returns>
    private static string GetLetterFromIndex(int index, char baseChar)
    {
        const int lettersInAlphabet = 26;

        if (index < lettersInAlphabet)
        {
            // Single letter: A-Z (or starting from baseChar)
            var charValue = (char)(baseChar + index);
            // Ensure we don't go beyond Z
            if (charValue > 'Z')
            {
                // Wrap around: calculate how many cycles we've done
                var cycles = (charValue - 'A') / lettersInAlphabet;
                var remainder = (charValue - 'A') % lettersInAlphabet;
                var firstChar = (char)('A' + cycles);
                var secondChar = (char)('A' + remainder);
                return $"{firstChar}{secondChar}";
            }
            return charValue.ToString();
        }
        else
        {
            // Multiple letters: AA, AB, ..., ZZ, AAA, etc.
            var cycles = index / lettersInAlphabet;
            var remainder = index % lettersInAlphabet;

            var firstChar = (char)(baseChar + cycles);
            // Handle overflow beyond Z
            if (firstChar > 'Z')
            {
                var firstCharCycles = (firstChar - 'A') / lettersInAlphabet;
                var firstCharRemainder = (firstChar - 'A') % lettersInAlphabet;
                var secondCharOverflow = (char)('A' + remainder);
                var prefixChar = (char)('A' + firstCharCycles);
                return $"{prefixChar}{(char)('A' + firstCharRemainder)}{secondCharOverflow}";
            }

            var secondCharNormal = (char)('A' + remainder);
            return $"{firstChar}{secondCharNormal}";
        }
    }
}

