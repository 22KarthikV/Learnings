namespace BankOfPratianAppln
{
    /// <summary>
    /// Interface defining the contract for account operations.
    /// </summary>
    public interface IAccount
    {
        string GetAccType();
        bool Open();
        bool Close();
        string AccNo { get; }
        string Name { get; set; }
        string Pin { get; set; }
        bool Active { get; set; }
        DateTime DateOfOpening { get; set; }
        double Balance { get; set; }
        PrivilegeType PrivilegeType { get; set; }
    }
}