using System;
namespace Tumakov
{
    internal class BankTransaction
    {
        public readonly DateTime TransactionDate;
        public readonly decimal Amount;
        public BankTransaction(decimal Amount)
        {
            TransactionDate = DateTime.Now;
            this.Amount = Amount;
        }
    }
}