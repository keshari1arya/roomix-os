/**
 * Utility functions for generating room numbers from patterns
 * Matches backend logic for consistency
 */

export enum RoomNumberPatternFormat {
  Numeric = 0,
  Alphanumeric = 1
}

export interface RoomNumberPattern {
  prefix: string;
  start: number;
  end: number;
  suffix?: string | null;
  format: RoomNumberPatternFormat;
}

/**
 * Generates a list of room numbers from a pattern definition
 * @param pattern Room number pattern
 * @returns List of generated room numbers
 */
export function generateRoomNumbers(pattern: RoomNumberPattern): string[] {
  const roomNumbers: string[] = [];

  if (pattern.format === RoomNumberPatternFormat.Numeric) {
    // Numeric pattern: Prefix + Start-End
    // Example: Prefix="1", Start=1, End=50 -> "101", "102", ..., "150"
    for (let i = pattern.start; i <= pattern.end; i++) {
      roomNumbers.push(`${pattern.prefix}${i}`);
    }
  } else {
    // Alphanumeric pattern: Prefix + Suffix + Letter sequence
    // Example: Prefix="2", Suffix="A", Start=1, End=26 -> "2A", "2B", ..., "2Z"
    const baseSuffix = pattern.suffix || 'A';
    const baseChar = baseSuffix.length > 0 ? baseSuffix.charCodeAt(0) : 'A'.charCodeAt(0);
    let currentValue = pattern.start;
    const endValue = pattern.end;

    while (currentValue <= endValue) {
      const letterIndex = currentValue - 1; // Convert to 0-based index (Start=1 -> index=0)
      const letter = getLetterFromIndex(letterIndex, baseChar);
      roomNumbers.push(`${pattern.prefix}${letter}`);
      currentValue++;
    }
  }

  return roomNumbers;
}

/**
 * Gets a letter sequence from an index for alphanumeric patterns
 * @param index 0-based index
 * @param baseChar Base character code to start from (e.g., 'A'.charCodeAt(0))
 * @returns Letter sequence (e.g., "A", "B", ..., "Z", "AA", "AB", etc.)
 */
function getLetterFromIndex(index: number, baseChar: number): string {
  const lettersInAlphabet = 26;

  if (index < lettersInAlphabet) {
    // Single letter: A-Z (or starting from baseChar)
    const charValue = baseChar + index;
    // Ensure we don't go beyond Z
    if (charValue > 'Z'.charCodeAt(0)) {
      // Wrap around: calculate how many cycles we've done
      const cycles = Math.floor((charValue - 'A'.charCodeAt(0)) / lettersInAlphabet);
      const remainder = (charValue - 'A'.charCodeAt(0)) % lettersInAlphabet;
      const firstChar = String.fromCharCode('A'.charCodeAt(0) + cycles);
      const secondChar = String.fromCharCode('A'.charCodeAt(0) + remainder);
      return `${firstChar}${secondChar}`;
    }
    return String.fromCharCode(charValue);
  } else {
    // Multiple letters: AA, AB, ..., ZZ, AAA, etc.
    const cycles = Math.floor(index / lettersInAlphabet);
    const remainder = index % lettersInAlphabet;

    const firstChar = String.fromCharCode(baseChar + cycles);
    // Handle overflow beyond Z
    if (firstChar.charCodeAt(0) > 'Z'.charCodeAt(0)) {
      const firstCharCycles = Math.floor((firstChar.charCodeAt(0) - 'A'.charCodeAt(0)) / lettersInAlphabet);
      const firstCharRemainder = (firstChar.charCodeAt(0) - 'A'.charCodeAt(0)) % lettersInAlphabet;
      const secondCharOverflow = String.fromCharCode('A'.charCodeAt(0) + remainder);
      const prefixChar = String.fromCharCode('A'.charCodeAt(0) + firstCharCycles);
      return `${prefixChar}${String.fromCharCode('A'.charCodeAt(0) + firstCharRemainder)}${secondCharOverflow}`;
    }

    const secondCharNormal = String.fromCharCode('A'.charCodeAt(0) + remainder);
    return `${firstChar}${secondCharNormal}`;
  }
}

/**
 * Formats a preview of room numbers (shows first N, ..., last N)
 * @param roomNumbers List of room numbers
 * @param maxDisplay Maximum number to display from each end
 * @returns Formatted preview string
 */
export function formatRoomNumberPreview(roomNumbers: string[], maxDisplay: number = 10): string {
  if (roomNumbers.length <= maxDisplay * 2) {
    return roomNumbers.join(', ');
  }

  const first = roomNumbers.slice(0, maxDisplay);
  const last = roomNumbers.slice(-maxDisplay);
  return `${first.join(', ')}, ..., ${last.join(', ')}`;
}

