using System;
using System.Collections.Generic;
using System.Linq;

namespace ATMProgram
{
    public class InsufficientBalanceException : Exception
    {
        public InsufficientBalanceException(string message) : base(message) { }
    }
    public class Transaction
    {
        public DateTime Date { get; set; }
        public string Description { get; set; }

        public Transaction(string description)
        {
            Date = DateTime.Now;
            Description = description;
        }
    }

    public class Card
    {
        public string PAN { get; set; } 
        public string PIN { get; set; } 
        public string CVC { get; set; } 
        public string ExpireDate { get; set; } 
        public double Balance { get; set; }

        public List<Transaction> Transactions { get; set; } = new List<Transaction>();

        public Card(string pan, string pin, string cvc, string expireDate, double balance)
        {
            PAN = pan;
            PIN = pin;
            CVC = cvc;
            ExpireDate = expireDate;
            Balance = balance;
        }

        public void Withdraw(double amount)
        {
            if (amount > Balance)
            {
                throw new InsufficientBalanceException("Balansda yeterli qeder meblag yoxdur.");
            }

            Balance -= amount;
            Transactions.Add(new Transaction($"Nagd pul cixarildi: {amount} AZN"));
        }

        public void Deposit(double amount)
        {
            Balance += amount;
            Transactions.Add(new Transaction($"Balansa kocurme daxil oldu: {amount} AZN"));
        }

        public void TransferTo(Card targetCard, double amount)
        {
            if (amount > Balance)
            {
                throw new InsufficientBalanceException("Balansda yeterli qeder meblag yoxdur.");
            }

            Balance -= amount;
            targetCard.Balance += amount;

            Transactions.Add(new Transaction($"Karta kocurme edildi ({MaskPAN(targetCard.PAN)}): {amount} AZN"));
            targetCard.Transactions.Add(new Transaction($"Karta kocurme daxil oldu ({MaskPAN(PAN)}): {amount} AZN"));
        }

        public static string MaskPAN(string pan)
        {
            if (string.IsNullOrEmpty(pan) || pan.Length < 4)
                return pan;

            return "**** **** **** " + pan.Substring(pan.Length - 4);
        }
    }

    public class User
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public Card CreditCard { get; set; }

        public User(string name, string surname, Card creditCard)
        {
            Name = name;
            Surname = surname;
            CreditCard = creditCard;
        }
    }
    public class Bank
    {
        public List<User> Users { get; set; } = new List<User>();

        public void AddUser(User user)
        {
            Users.Add(user);
        }

        public User FindUserByPin(string pin)
        {
            return Users.FirstOrDefault(u => u.CreditCard.PIN == pin);
        }

        public User FindUserByPan(string pan)
        {
            return Users.FirstOrDefault(u => u.CreditCard.PAN == pan);
        }

        public void ShowCardBalance(Card card)
        {
            Console.WriteLine($"Cari balansiniz: {card.Balance} AZN");
        }
    }
    public static class MenuHelper
    {
        public static int ShowMenu(string title, string[] options)
        {
            int selected = 0;
            ConsoleKey key;

            do
            {
                Console.Clear();
                if (!string.IsNullOrEmpty(title))
                {
                    Console.WriteLine(title);
                    Console.WriteLine(new string('-', title.Length));
                }

                for (int i = 0; i < options.Length; i++)
                {
                    if (i == selected)
                    {
                        Console.BackgroundColor = ConsoleColor.Gray;
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.WriteLine($" > {options[i]} ");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"   {options[i]} ");
                    }
                }

                Console.WriteLine();
                Console.WriteLine("(Yuxari/Asagi ox duymeleri ile secin, Enter ile tesdiqleyin)");

                key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.UpArrow)
                {
                    selected--;
                    if (selected < 0) selected = options.Length - 1;
                }
                else if (key == ConsoleKey.DownArrow)
                {
                    selected++;
                    if (selected > options.Length - 1) selected = 0;
                }

            } while (key != ConsoleKey.Enter);

            return selected;
        }

        public static void Pause()
        {
            Console.WriteLine();
            Console.WriteLine("Davam etmek ucun herhansi bir duymeye basin...");
            Console.ReadKey(true);
        }
    }

    class Program
    {
        static Bank bank = new Bank();

        static void Main(string[] args)
        {
            SeedUsers();
            RunATM();
        }

        static void SeedUsers()
        {
            bank.AddUser(new User("Xeyyam", "Qasimov",
                new Card("4169738856781234", "1111", "123", "06/2027", 500)));

            bank.AddUser(new User("Nicat", "Elesgerov",
                new Card("4169738856785678", "2222", "456", "09/2026", 320)));

            bank.AddUser(new User("Seymur", "Merdiyev",
                new Card("4169738856789012", "3333", "789", "12/2028", 450)));

            bank.AddUser(new User("Natiq", "Baxsiyev",
                new Card("4169738856783456", "4444", "321", "03/2027", 380)));

            bank.AddUser(new User("Mehemmed", "Kelbiyev",
                new Card("4169738856787890", "5555", "654", "11/2025", 420)));
        }

        static void RunATM()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("BANKOMATA XOS GELMISINIZ ");
                Console.WriteLine();
                Console.Write("Kart nomrenizi daxil edin (16 reqem): ");

                string pan = ReadPan();

                User user = bank.FindUserByPan(pan);

                if (user == null)
                {
                    Console.WriteLine();
                    Console.WriteLine("Bu nomreye aid kart tapilmadi.");
                    MenuHelper.Pause();
                    continue;
                }

                Console.WriteLine();
                Console.Write("PIN kodunuzu daxil edin: ");
                string pin = ReadPin();

                if (user.CreditCard.PIN != pin)
                {
                    Console.WriteLine();
                    Console.WriteLine("PIN kod sehvdir.");
                    MenuHelper.Pause();
                    continue;
                }

                ShowMainMenu(user);
            }
        }

        static string ReadPan()
        {
            string pan = "";
            ConsoleKey key;

            do
            {
                var keyInfo = Console.ReadKey(true);
                key = keyInfo.Key;

                if (key == ConsoleKey.Backspace && pan.Length > 0)
                {
                    pan = pan.Substring(0, pan.Length - 1);
                    Console.Write("\b \b");
                }
                else if (char.IsDigit(keyInfo.KeyChar) && pan.Length < 16)
                {
                    pan += keyInfo.KeyChar;
                    Console.Write(keyInfo.KeyChar);
                }

            } while (key != ConsoleKey.Enter);

            return pan;
        }

        static string ReadPin()
        {
            string pin = "";
            ConsoleKey key;

            do
            {
                var keyInfo = Console.ReadKey(true);
                key = keyInfo.Key;

                if (key == ConsoleKey.Backspace && pin.Length > 0)
                {
                    pin = pin.Substring(0, pin.Length - 1);
                    Console.Write("\b \b");
                }
                else if (!char.IsControl(keyInfo.KeyChar) && pin.Length < 4)
                {
                    pin += keyInfo.KeyChar;
                    Console.Write("*");
                }

            } while (key != ConsoleKey.Enter);

            return pin;
        }

        static void ShowMainMenu(User user)
        {
            bool exitToPin = false;

            while (!exitToPin)
            {
                string title = $"{user.Name} {user.Surname} xos gelmisiniz. Zehmet olmasa asagidakilardan birini secin:";
                string[] options = { "Balans", "Nagd pul", "Edilen emeliyyatlarin siyahisi", "Kartdan karta kocurme", "Cixis" };

                int choice = MenuHelper.ShowMenu(title, options);

                switch (choice)
                {
                    case 0:
                        ShowBalance(user);
                        break;
                    case 1:
                        CashWithdrawMenu(user);
                        break;
                    case 2:
                        ShowTransactionsMenu(user);
                        break;
                    case 3:
                        TransferMenu(user);
                        break;
                    case 4:
                        exitToPin = true;
                        break;
                }
            }
        }

        static void ShowBalance(User user)
        {
            Console.Clear();
            Console.WriteLine(" BALANS ");
            bank.ShowCardBalance(user.CreditCard);
            MenuHelper.Pause();
        }

        static void CashWithdrawMenu(User user)
        {
            string title = "Nagd pul cixarmaq ucun meblag secin:";
            string[] options = { "10 AZN", "20 AZN", "50 AZN", "100 AZN", "Diger (oz meblaginizi daxil edin)", "Geri" };

            int choice = MenuHelper.ShowMenu(title, options);

            double amount = 0;
            bool cancelled = false;

            switch (choice)
            {
                case 0: amount = 10; break;
                case 1: amount = 20; break;
                case 2: amount = 50; break;
                case 3: amount = 100; break;
                case 4:
                    amount = AskCustomAmount();
                    if (amount <= 0) cancelled = true;
                    break;
                case 5:
                    cancelled = true;
                    break;
            }

            if (cancelled)
                return;

            Console.Clear();
            try
            {
                user.CreditCard.Withdraw(amount);
                Console.WriteLine($"{amount} AZN ugurla cixarildi.");
                Console.WriteLine($"Yeni balansiniz: {user.CreditCard.Balance} AZN");
            }
            catch (InsufficientBalanceException ex)
            {
                Console.WriteLine("XETA: " + ex.Message);
            }

            MenuHelper.Pause();
        }

        static double AskCustomAmount()
        {
            Console.Clear();
            Console.Write("Cixarmaq istediyiniz meblagi yazin (AZN): ");
            string input = Console.ReadLine();

            if (double.TryParse(input, out double amount) && amount > 0)
            {
                return amount;
            }

            Console.WriteLine("Yanlis meblag daxil edildi.");
            MenuHelper.Pause();
            return 0;
        }

        static void ShowTransactionsMenu(User user)
        {
            string title = "Hansi muddet ucun emeliyyatlari gormek isteyirsiniz?";
            string[] options = { "Son 1 gun", "Son 5 gun", "Son 10 gun", "Geri" };

            int choice = MenuHelper.ShowMenu(title, options);

            int days;
            switch (choice)
            {
                case 0: days = 1; break;
                case 1: days = 5; break;
                case 2: days = 10; break;
                default: return;
            }

            DateTime threshold = DateTime.Now.AddDays(-days);
            var filtered = user.CreditCard.Transactions
                .Where(t => t.Date >= threshold)
                .OrderByDescending(t => t.Date)
                .ToList();

            Console.Clear();
            Console.WriteLine($"SON {days} GUNUN EMELIYYATLARI");

            if (filtered.Count == 0)
            {
                Console.WriteLine("Bu muddet icinde hec bir emeliyyat tapilmadi.");
            }
            else
            {
                foreach (var t in filtered)
                {
                    Console.WriteLine($"[{t.Date:dd.MM.yyyy HH:mm:ss}] {t.Description}");
                }
            }

            MenuHelper.Pause();
        }

        static void TransferMenu(User user)
        {
            Console.Clear();
            Console.WriteLine("KARTDAN KARTA KOCURME");
            Console.Write("Kocurme etmek istediyiniz kartin nomresini daxil edin (16 reqem): ");
            string targetPan = ReadPan();

            User targetUser = bank.FindUserByPan(targetPan);

            if (targetUser == null)
            {
                Console.WriteLine();
                Console.WriteLine("Bu nomreye aid kart tapilmadi.");
                MenuHelper.Pause();
                return;
            }

            if (targetUser.CreditCard.PAN == user.CreditCard.PAN)
            {
                Console.WriteLine();
                Console.WriteLine("Oz kartiniza kocurme ede bilmezsiniz.");
                MenuHelper.Pause();
                return;
            }

            Console.Write("Kocurmek istediyiniz meblagi yazin (AZN): ");
            string input = Console.ReadLine();

            if (!double.TryParse(input, out double amount) || amount <= 0)
            {
                Console.WriteLine("Yanlis meblag daxil edildi.");
                MenuHelper.Pause();
                return;
            }

            try
            {
                user.CreditCard.TransferTo(targetUser.CreditCard, amount);
                Console.WriteLine($"{amount} AZN basqa karta ugurla kocuruldu.");
                Console.WriteLine($"Yeni balansiniz: {user.CreditCard.Balance} AZN");
            }
            catch (InsufficientBalanceException ex)
            {
                Console.WriteLine("XETA: " + ex.Message);
            }

            MenuHelper.Pause();
        }
    }
}