using System.Data.SqlClient;
using System.Configuration;
using System.Security.Principal;
using BankOfPratianAppln;
using Microsoft.VisualBasic;
using System.Transactions;
using System;
using System.Collections.Generic;
using NLog.Internal;


namespace BankOfPratianAppln.DataAccess
{
    public static class DatabaseConnection
    {
        public static SqlConnection GetConnection()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["BankOfPratianDB"].ConnectionString;
            return new SqlConnection(connectionString);
        }
    }
}



namespace BankOfPratianAppln.DataAccess
{
    public interface IAccountRepository
    {
        void CreateAccount(IAccount account);
        IAccount GetAccount(string accNo);
        bool UpdateAccount(IAccount account);
        bool DeleteAccount(string accNo);
        int GetTotalAccountCount();
        Dictionary<AccountType, int> GetAccountCountByType();
        double GetTotalBankWorth();
    }
}

/*using System;
using System.Data.SqlClient;
using BankOfPratianAppln;*/

namespace BankOfPratianAppln.DataAccess
{
    public class AccountRepository : IAccountRepository
    {
        public void CreateAccount(IAccount account)
        {
            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand("INSERT INTO ACCOUNT (accNo, name, pin, active, dtOfOpening, balance, privilegeType, accType) VALUES (@accNo, @name, @pin, @active, @dtOfOpening, @balance, @privilegeType, @accType)", connection))
                    {
                        command.Parameters.AddWithValue("@accNo", account.AccNo);
                        command.Parameters.AddWithValue("@name", account.Name);
                        command.Parameters.AddWithValue("@pin", account.Pin);
                        command.Parameters.AddWithValue("@active", account.Active);
                        command.Parameters.AddWithValue("@dtOfOpening", account.DateOfOpening);
                        command.Parameters.AddWithValue("@balance", account.Balance);
                        command.Parameters.AddWithValue("@privilegeType", account.PrivilegeType.ToString());
                        command.Parameters.AddWithValue("@accType", account.GetAccType());
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Error creating account", ex);
            }
        }

        public IAccount GetAccount(string accNo)
        {
            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand("SELECT * FROM ACCOUNT WHERE accNo = @accNo", connection))
                    {
                        command.Parameters.AddWithValue("@accNo", accNo);
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return CreateAccountFromReader(reader);
                            }
                        }
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Error retrieving account", ex);
            }
        }

        public bool UpdateAccount(IAccount account)
        {
            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand("UPDATE ACCOUNT SET name = @name, pin = @pin, active = @active, balance = @balance, privilegeType = @privilegeType WHERE accNo = @accNo", connection))
                    {
                        command.Parameters.AddWithValue("@name", account.Name);
                        command.Parameters.AddWithValue("@pin", account.Pin);
                        command.Parameters.AddWithValue("@active", account.Active);
                        command.Parameters.AddWithValue("@balance", account.Balance);
                        command.Parameters.AddWithValue("@privilegeType", account.PrivilegeType.ToString());
                        command.Parameters.AddWithValue("@accNo", account.AccNo);
                        int rowsAffected = command.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Error updating account", ex);
            }
        }

        public bool DeleteAccount(string accNo)
        {
            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand("DELETE FROM ACCOUNT WHERE accNo = @accNo", connection))
                    {
                        command.Parameters.AddWithValue("@accNo", accNo);
                        int rowsAffected = command.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Error deleting account", ex);
            }
        }

        public int GetTotalAccountCount()
        {
            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand("SELECT COUNT(*) FROM ACCOUNT", connection))
                    {
                        return (int)command.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Error getting total account count", ex);
            }
        }

        public Dictionary<AccountType, int> GetAccountCountByType()
        {
            try
            {
                var result = new Dictionary<AccountType, int>();
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand("SELECT accType, COUNT(*) as count FROM ACCOUNT GROUP BY accType", connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                AccountType type = (AccountType)Enum.Parse(typeof(AccountType), reader["accType"].ToString());
                                int count = Convert.ToInt32(reader["count"]);
                                result[type] = count;
                            }
                        }
                    }
                }
                return result;
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Error getting account count by type", ex);
            }
        }

        public double GetTotalBankWorth()
        {
            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand("SELECT SUM(balance) FROM ACCOUNT", connection))
                    {
                        object result = command.ExecuteScalar();
                        return result == DBNull.Value ? 0 : Convert.ToDouble(result);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Error getting total bank worth", ex);
            }
        }

        private IAccount CreateAccountFromReader(SqlDataReader reader)
        {
            string accType = reader["accType"].ToString();
            IAccount account = accType == "Savings" ? new Savings() : (IAccount)new Current();

            account.AccNo = reader["accNo"].ToString();
            account.Name = reader["name"].ToString();
            account.Pin = reader["pin"].ToString();
            account.Active = Convert.ToBoolean(reader["active"]);
            account.DateOfOpening = Convert.ToDateTime(reader["dtOfOpening"]);
            account.Balance = Convert.ToDouble(reader["balance"]);
            account.PrivilegeType = (PrivilegeType)Enum.Parse(typeof(PrivilegeType), reader["privilegeType"].ToString());

            return account;
        }
    }
}



namespace BankOfPratianAppln.DataAccess
{
    public interface ITransactionRepository
    {
        void CreateTransaction(Transaction transaction);
        List<Transaction> GetTransactionsByAccount(string accNo);
        List<Transaction> GetTransactionsByType(TransactionTypes type);
        List<Transaction> GetTransactionsForToday();
    }
}



namespace BankOfPratianAppln.DataAccess
{
    public class TransactionRepository : ITransactionRepository
    {
        public void CreateTransaction(Transaction transaction)
        {
            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand("INSERT INTO TRANSACTION (TransID, TransactionType, accNo, TransDate, amount) VALUES (@TransID, @TransactionType, @accNo, @TransDate, @amount)", connection))
                    {
                        command.Parameters.AddWithValue("@TransID", transaction.TransID);
                        command.Parameters.AddWithValue("@TransactionType", transaction.GetType().Name);
                        command.Parameters.AddWithValue("@accNo", transaction.FromAccount.AccNo);
                        command.Parameters.AddWithValue("@TransDate", transaction.TranDate);
                        command.Parameters.AddWithValue("@amount", transaction.Amount);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Error creating transaction", ex);
            }
        }

        public List<Transaction> GetTransactionsByAccount(string accNo)
        {
            try
            {
                var transactions = new List<Transaction>();
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand("SELECT * FROM TRANSACTION WHERE accNo = @accNo", connection))
                    {
                        command.Parameters.AddWithValue("@accNo", accNo);
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                transactions.Add(CreateTransactionFromReader(reader));
                            }
                        }
                    }
                }
                return transactions;
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Error retrieving transactions by account", ex);
            }
        }

        public List<Transaction> GetTransactionsByType(TransactionTypes type)
        {
            try
            {
                var transactions = new List<Transaction>();
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand("SELECT * FROM TRANSACTION WHERE TransactionType = @TransactionType", connection))
                    {
                        command.Parameters.AddWithValue("@TransactionType", type.ToString());
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                transactions.Add(CreateTransactionFromReader(reader));
                            }
                        }
                    }
                }
                return transactions;
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Error retrieving transactions by type", ex);
            }
        }

        public List<Transaction> GetTransactionsForToday()
        {
            try
            {
                var transactions = new List<Transaction>();
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand("SELECT * FROM TRANSACTION WHERE CAST(TransDate AS DATE) = CAST(GETDATE() AS DATE)", connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                transactions.Add(CreateTransactionFromReader(reader));
                            }
                        }
                    }
                }
                return transactions;
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Error retrieving transactions for today", ex);
            }
        }

        private Transaction CreateTransactionFromReader(SqlDataReader reader)
        {
            var transaction = new Transaction
            {
                TransID = Convert.ToInt32(reader["TransID"]),
                FromAccount = new Savings { AccNo = reader["accNo"].ToString() }, // Simplified, you might need to fetch the actual account
                TranDate = Convert.ToDateTime(reader["TransDate"]),
                Amount = Convert.ToDouble(reader["amount"])
            };
            return transaction;
        }
    }
}



namespace BankOfPratianAppln.DataAccess
{
    public interface IPolicyRepository
    {
        IPolicy GetPolicy(string accType, string privilege);
        void UpdatePolicy(string accType, string privilege, double minBalance, double rateOfInterest);
    }
}



namespace BankOfPratianAppln.DataAccess
{
    public class PolicyRepository : IPolicyRepository
    {
        public IPolicy GetPolicy(string accType, string privilege)
        {
            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand("SELECT * FROM POLICY WHERE accType = @accType AND privilege = @privilege", connection))
                    {
                        command.Parameters.AddWithValue("@accType", accType);
                        command.Parameters.AddWithValue("@privilege", privilege);
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new Policy(
                                    Convert.ToDouble(reader["minBalance"]),
                                    Convert.ToDouble(reader["rateOfInterest"])
                                );
                            }
                        }
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Error retrieving policy", ex);
            }
        }

        public void UpdatePolicy(string accType, string privilege, double minBalance, double rateOfInterest)
        {
            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    using (var command = new SqlCommand("UPDATE POLICY SET minBalance = @minBalance, rateOfInterest = @rateOfInterest WHERE accType = @accType AND privilege = @privilege", connection))
                    {
                        command.Parameters.AddWithValue("@minBalance", minBalance);
                        command.Parameters.AddWithValue("@rateOfInterest", rateOfInterest);
                        command.Parameters.AddWithValue("@accType", accType);
                        command.Parameters.AddWithValue("@privilege", privilege);
                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected == 0)
                        {
                            throw new DatabaseException("Policy not found for update");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Error updating policy", ex);
            }
        }
    }
}


namespace BankOfPratianAppln.DataAccess
{
    public interface IExternalBankRepository
    {
        bool PerformExternalTransfer(ExternalTransfer transfer);
        List<ExternalTransfer> GetPendingExternalTransfers();
    }
}