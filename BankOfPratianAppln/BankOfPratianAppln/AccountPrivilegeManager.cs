namespace BankOfPratianAppln
{
    /// <summary>
    /// Manages account privileges and their associated daily limits.
    /// </summary>
    public class AccountPrivilegeManager
    {
        private static Dictionary<PrivilegeType, double> dailyLimits = new Dictionary<PrivilegeType, double>
        {
            {PrivilegeType.REGULAR, 100000.0},
            {PrivilegeType.GOLD, 200000.0},
            {PrivilegeType.PREMIUM, 300000.0}
        };

        /// <summary>
        /// Retrieves the daily limit for a given privilege type.
        /// </summary>
        /// <param name="privilegeType">The privilege type for which to get the daily limit.</param>
        /// <returns>The daily limit associated with the specified privilege type.</returns>
        /// <exception cref="InvalidPrivilegeTypeException">Thrown if the provided privilege type is not valid.</exception>
        public static double GetDailyLimit(PrivilegeType privilegeType)
        {
            if (dailyLimits.TryGetValue(privilegeType, out double limit))
            {
                return limit;
            }
            throw new InvalidPrivilegeTypeException($"Invalid privilege type: {privilegeType}");
        }
    }
}