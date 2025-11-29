/**
 * Spa module constants
 * These values match the backend SpaConstants and should be kept in sync
 */
export const SPA_CONSTANTS = {
  /**
   * Slot alignment interval in minutes. All spa appointment slots must start at intervals divisible by this value.
   * For example, if set to 15, slots can only start at :00, :15, :30, or :45 minutes past the hour.
   */
  SLOT_ALIGNMENT_MINUTES: 15,

  /**
   * Maximum slot duration in minutes (3 hours).
   * Treatments cannot exceed this duration.
   */
  MAX_SLOT_DURATION_MINUTES: 180,
} as const;

