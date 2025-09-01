namespace BankOfPratianAppln
{
    /// <summary>
    /// A factory class responsible for creating policies based on account type and privilege level.
    /// </summary>
    public class PolicyFactory
    {
        private static PolicyFactory instance;
        private Dictionary<string, IPolicy> policies;

        private PolicyFactory()
        {
            policies = new Dictionary<string, IPolicy>
            {
                {"SAVINGS-REGULAR", new Policy(5000.0, 4.0)},
                {"SAVINGS-GOLD", new Policy(25000.0, 4.25)},
                {"SAVINGS-PREMIUM", new Policy(100000.0, 4.75)},
                {"CURRENT-REGULAR", new Policy(25000.0, 2.0)},
                {"CURRENT-GOLD", new Policy(100000.0, 2.25)},
                {"CURRENT-PREMIUM", new Policy(300000.0, 2.75)}
            };
        }

        /// <summary>
        /// Retrieves the singleton instance of the PolicyFactory.
        /// </summary>
        /// <returns>The singleton instance of PolicyFactory.</returns>
        public static PolicyFactory GetInstance()
        {
            if (instance == null)
            {
                instance = new PolicyFactory();
            }
            return instance;
        }

        /// <summary>
        /// Creates a policy based on the specified account type and privilege level.
        /// </summary>
        /// <param name="accType">The type of the account (e.g., SAVINGS, CURRENT).</param>
        /// <param name="privilege">The privilege level of the account (e.g., REGULAR, GOLD, PREMIUM).</param>
        /// <returns>The policy associated with the specified account type and privilege level.</returns>
        /// <exception cref="InvalidPolicyTypeException">Thrown if the provided account type and privilege level combination is not valid.</exception>
        public IPolicy CreatePolicy(string accType, string privilege)
        {
            string key = $"{accType.ToUpper()}-{privilege.ToUpper()}";
            if (policies.TryGetValue(key, out IPolicy policy))
            {
                return policy;
            }
            throw new InvalidPolicyTypeException($"Invalid policy type: {key}");
        }
    }
}