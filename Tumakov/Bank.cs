using System;
using System.Collections;
using System.IO;
namespace Tumakov
{
    enum TypeAccount
    {
        savings,
        current
    }
    internal class Bank
    {
        private TypeAccount savings;
        private TypeAccount current;
        private decimal number_account;
        private long balance;
        private Queue transactionsQueue;
        public void Random_Generator() // Метод для генерации
        {
            Random generator = new Random();
            this.number_account = generator.Next();
            Console.WriteLine($"Номер вашего счёта {number_account}");
        }

        public Bank(long balance = 0) // Первый конструктор
        {
            transactionsQueue = new Queue();
            Console.Write("Введите ваш баланс: ");
            string balance_of_account = Console.ReadLine();
            if (long.TryParse(balance_of_account, out long balance_of_account2))
            {
                this.balance = balance_of_account2;
                Console.WriteLine($"Ваш баланс: {balance_of_account2}");
            }
            Random_Generator();
        }
        public Bank(TypeAccount savings, TypeAccount current) // Второй конструктор
        {
            transactionsQueue = new Queue();
            Console.Write("Введите ваш тип банковского счёта (savings или current): ");
            string Type_of_Account = Console.ReadLine();
            if (Type_of_Account is "savings")
            {
                Console.WriteLine($"Тип вашего счёта {TypeAccount.savings}");
            }
            else
            {
                Console.WriteLine($"Тип вашего счёта {TypeAccount.current}");
            }
            Random_Generator();
        }
        public Bank(TypeAccount savings, TypeAccount current, long balance = 0) // Третий конструктор
        {
            transactionsQueue = new Queue();
            Console.Write("Введите ваш баланс: ");
            string balance_of_account = Console.ReadLine();
            if (long.TryParse(balance_of_account, out long balance_of_account2))
            {
                this.balance = balance_of_account2;
                Console.WriteLine($"Ваш баланс: {balance_of_account2}");
            }
            Console.Write("Введите ваш тип банковского счёта (savings или current): ");
            string Type_of_Account = Console.ReadLine();
            if (Type_of_Account is "savings")
            {
                Console.WriteLine($"Тип вашего счёта {TypeAccount.savings}");
            }
            else
            {
                Console.WriteLine($"Тип вашего счёта {TypeAccount.current}");
            }
            Random_Generator();
        }

        public void Translate(TypeAccount savings, TypeAccount current, long balance) // Метод для перевода
        {
            Console.Write("Введите номер счёта: ");
            string inputNumber = Console.ReadLine();
            if (decimal.TryParse(inputNumber, out decimal outputNumber))
            {
                this.number_account = outputNumber;
            }
            Console.Write("Выберите тип счёта, current или savings: ");
            string inputType = Console.ReadLine();
            if (inputType is "current")
            {
                Console.WriteLine($"Тип счёта {TypeAccount.current}");
            }
            else if (inputType is "savings")
            {
                Console.WriteLine($"Тип счёта {TypeAccount.savings}");
            }
            else
            {
                Console.WriteLine("Некорректный тип счёта.");
                return;
            }
            Console.Write("Введите баланс счёта: ");
            string inputBalance = Console.ReadLine();
            if (long.TryParse(inputBalance, out long outputBalance))
            {
                this.balance = outputBalance;
            }
            Console.Write("Выберите тип счёта откуда собираетесь перевести средства, current или savings: ");
            string inputTypeAccount = Console.ReadLine();
            if (inputTypeAccount is "current")
            {
                Console.WriteLine($"Будем переводить из счёта {inputTypeAccount}");
            }
            else if (inputTypeAccount is "savings")
            {
                Console.WriteLine($"Будем переводить из счёта {inputTypeAccount}");
            }
            else
            {
                Console.WriteLine("Некорректный тип счёта.");
                return;
            }
            Console.Write("Выберите тип счёта куда собираетесь перевести средства, current или savings: ");
            string inputTypeAccountTo = Console.ReadLine();
            if (inputTypeAccountTo is "savings")
            {
                Console.WriteLine($"Будем переводить на счёт {inputTypeAccountTo}");
            }
            Console.Write("Введите сумму, которую хотите перевести: ");
            string inputSum = Console.ReadLine();
            if ((long.TryParse(inputSum, out long outputSum)) && ((outputSum > this.balance)))
            {
                Console.WriteLine("Недостаточно средств для перевода.");
                return;
            }
            else
            {
                this.balance -= outputSum;
                Console.WriteLine($"Перевод на сумму {outputSum} выполнен успешно.");
                Console.WriteLine($"Остаток на счёте: {this.balance}");
            }
        }
        public void Take_Off() // Метод для снятия
        {
            Console.Write("Введите сумму, которую хотите снять: ");
            string needs_to_be_withdrawn = Console.ReadLine();
            if ((long.TryParse(needs_to_be_withdrawn, out long withdrawn_money)) && (withdrawn_money <= this.balance))
            {
                BankTransaction withdrawalTransaction = new BankTransaction(-withdrawn_money);
                transactionsQueue.Enqueue(withdrawalTransaction);
                this.balance -= withdrawn_money;
                Console.WriteLine($"Деньги сняты, ваш остаток: {this.balance}");
            }
            else
            {
                Console.WriteLine("Недостаточно средств");
            }
        }
        public void Add() // Метод для внесения
        {
            Console.Write("Введите сумму, которую хотите внести: ");
            string money_to_add = Console.ReadLine();
            if (long.TryParse(money_to_add, out long money_to_add_now))
            {
                BankTransaction depositTransaction = new BankTransaction(money_to_add_now);
                transactionsQueue.Enqueue(depositTransaction);
                this.balance += money_to_add_now;
                Console.WriteLine($"Деньги внесены, ваш баланс: {this.balance}");
            }
        }
        public void ShowTransactionHistory()
        {
            if ((transactionsQueue.Count is 0) || (transactionsQueue is null))
            {
                Console.WriteLine("История транзакций пуста.");
            }
            foreach (BankTransaction transaction in transactionsQueue)
            {
                Console.WriteLine($"Время: {transaction.TransactionDate:dd.MM.yyyy HH:mm:ss}");
            }
        }
        public void Dispose()
        {
            StreamWriter streamWriter = new StreamWriter("Task_number9.3.txt");
            streamWriter.WriteLine($"Счёт: {number_account}");
            foreach (BankTransaction transaction in transactionsQueue)
            {
                streamWriter.WriteLine(transaction.TransactionDate + " " + transaction.Amount + " руб.");
            }
            streamWriter.WriteLine($"Баланс: {balance}");
            streamWriter.Close();
            GC.SuppressFinalize(this);
        }
    }
    }
