using System;
namespace Tumakov
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Задание 9.1"); // Задание номер 9.1
            Bank bank1 = new Bank();
            Bank bank2 = new Bank(TypeAccount.savings, TypeAccount.current);
            Bank bank3 = new Bank(TypeAccount.savings, TypeAccount.current, 0);
            Console.WriteLine("Задание 9.2"); // Задание номер 9.2
            Bank bank4 = new Bank();
            bank4.Take_Off();
            bank4.ShowTransactionHistory();
            Console.WriteLine("Задание номер 9.3"); // Задание номер 9.3
            Bank bank5 = new Bank();
            bank5.Take_Off();
            bank5.Dispose();
        }
    }
}
