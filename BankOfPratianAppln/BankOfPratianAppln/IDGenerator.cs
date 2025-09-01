namespace BankOfPratianAppln
{
    /// <summary>
    /// Utility class for generating unique IDs.
    /// </summary>
    public static class IDGenerator
    {
        private static int ID = 1000;

        public static int GenerateID()
        {
            return ID++;
        }
    }
}