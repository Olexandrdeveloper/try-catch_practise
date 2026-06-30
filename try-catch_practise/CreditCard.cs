using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace try_catch_practise
{
    internal class CreditCard
    {
        private string _number;
        private string _pib;
        private string _cvc;
        private string _expiryDate;
        private int _balance;

        public string Number
        {
            get
            {
                return _number;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    Console.WriteLine("Номер картки не може бути порожнім");
                else if (!long.TryParse(value, out _) || value.Length < 13 || value.Length > 19)
                    Console.WriteLine("Неправильний формат номера картки");
                else
                    _number = value;
            }
        }

        public string Pib
        {
            get
            {
                return _pib;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    Console.WriteLine("ПІБ не може бути порожнім");
                else
                    _pib = value;
            }
        }

        public string Cvc
        {
            get
            {
                return _cvc;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    Console.WriteLine("CVC код не може бути порожнім");
                else if (!int.TryParse(value, out _) || value.Length != 3)
                    Console.WriteLine("CVC код повинен складатися з 3 цифр");
                else
                    _cvc = value;
            }
        }

        public string ExpiryDate
        {
            get
            {
                return _expiryDate;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    Console.WriteLine("Термін дії не може бути порожнім");
                else
                    _expiryDate = value;
            }
        }

        public int Balance
        {
            get
            {
                return _balance;
            }
            set
            {
                if (value < 0)
                    Console.WriteLine("Баланс не може бути від'ємним");
                else
                    _balance = value;
            }
        }

        public CreditCard(string? number, string? pib, string? cvc, string? expiryDate, int balance)
        {
            Number = number;
            Pib = pib;
            Cvc = cvc;
            ExpiryDate = expiryDate;
            Balance = balance;
        }

        public void show()
        {
            Console.WriteLine("==================================");
            Console.WriteLine($"Номер картки: {Number}");
            Console.WriteLine($"ПІБ: {Pib}");
            Console.WriteLine($"CVC: {Cvc}");
            Console.WriteLine($"Термін дії: {ExpiryDate}");
            Console.WriteLine($"Баланс: {Balance}");
        }

        // Перевантаження
        public static CreditCard operator +(CreditCard card, int amount)
        {
            card.Balance += amount;
            return card;
        }

        public static CreditCard operator -(CreditCard card, int amount)
        {
            if (card.Balance < amount)
            {
                Console.WriteLine("Недостатньо коштів на картці");
                return card;
            }
            card.Balance -= amount;
            return card;
        }

        public static bool operator ==(CreditCard card1, CreditCard card2)
        {
            return card1.Cvc == card2.Cvc;
        }

        public static bool operator !=(CreditCard card1, CreditCard card2)
        {
            return !(card1 == card2);
        }

        public static bool operator >(CreditCard card1, CreditCard card2)
        {
            return card1.Balance > card2.Balance;
        }

        public static bool operator <(CreditCard card1, CreditCard card2)
        {
            return !(card1 > card2);
        }

        public override int GetHashCode()
        {
            return Cvc.GetHashCode();
        }

        public override bool Equals(object? obj)
        {
            if (obj is CreditCard card)
            {
                return this == card;
            }
            return false;
        }
    }
}
