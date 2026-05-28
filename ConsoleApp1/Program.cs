using BankEventsApp;
using System;

namespace BankEventsApp
{
    // Спочатку оголошуємо тип делегату для наших подій.
    // Він не повертає значень (void) і приймає поточний баланс як параметр.
    public delegate void AccountHandler(double currentBalance);

    public class BankAccount
    {
        // Приватне поле для збереження балансу (Завдання 1.1)
        private double _balance;

        // Події, які спрацьовують при поповненні та знятті коштів (Завдання 1.2)
        public event AccountHandler BalanceChangedDeposit;
        public event AccountHandler BalanceChangedWithdraw;

        // Конструктор для ініціалізації початкового балансу
        public BankAccount(double initialBalance)
        {
            _balance = initialBalance;
        }

        // Метод для поповнення рахунку (Завдання 1.3)
        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                _balance += amount;

                // Якщо на подію хтось підписаний — викликаємо її та передаємо новий баланс
                if (BalanceChangedDeposit != null)
                {
                    BalanceChangedDeposit(_balance);
                }
            }
        }

        // Метод для зняття коштів (Завдання 1.3)
        public void Withdraw(double amount)
        {
            if (amount > 0 && _balance >= amount)
            {
                _balance -= amount;

                // Викликаємо подію зняття коштів
                if (BalanceChangedWithdraw != null)
                {
                    BalanceChangedWithdraw(_balance);
                }
            }
            else
            {
                Console.WriteLine("Помилка: Недостатньо коштів або невірна сума!");
            }
        }
    }
}
public class AccountMonitor
{
    // Метод, який виводить новий баланс на консоль (Завдання 2.2)
    // Структура параметрів (double balance) має точно збігатися з делегатом AccountHandler
    public void OnBalanceChanged(double currentBalance)
    {
        Console.WriteLine($"[МОНІТОР] Баланс рахунку змінився! Поточний стан: {currentBalance} грн.");
    }
}

internal class Program
{
    private static void Main(string[] args)
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            BankAccount account = new BankAccount(1000);
            AccountMonitor monitor = new AccountMonitor();

            account.BalanceChangedDeposit += monitor.OnBalanceChanged;
            account.BalanceChangedWithdraw += monitor.OnBalanceChanged;

            bool running = true;
            while (running)
            {
                Console.Clear();
                Console.WriteLine("=== СИСТЕМА КЕРУВАННЯ БАНКІВСЬКИМ РАХУНКОМ ===");
                Console.WriteLine("1. Поповнити рахунок (Депозит)");
                Console.WriteLine("2. Зняти кошти");
                Console.WriteLine("3. Вихід");
                Console.Write("\nВиберіть дію: ");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        Console.Write("Введіть суму для поповнення: ");
                        if (double.TryParse(Console.ReadLine(), out double depAmount))
                        {
                            account.Deposit(depAmount);
                        }
                        break;
                    case "2":
                        Console.Write("Введіть суму для зняття: ");
                        if (double.TryParse(Console.ReadLine(), out double withAmount))
                        {
                            account.Withdraw(withAmount);
                        }
                        break;
                    case "3":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Невірний вибір. Спробуйте ще раз.");
                        break;
                }

                if (running)
                {
                    Console.WriteLine("\nНатисніть Enter, щоб продовжити...");
                    Console.ReadLine();
                }
            }
        }
    }
}