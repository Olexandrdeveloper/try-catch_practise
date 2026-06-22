using System;
using System.Collections.Generic;
using System.Text;

namespace try_catch_practise
{
    internal class CreditCard
    {
        private string? number;
        private string? pib;
        private string? cvc;
        private string? expiryDate;

        public CreditCard(string? number, string? pib, string? cvc, string? expiryDate)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(number) || string.IsNullOrWhiteSpace(pib) || string.IsNullOrWhiteSpace(cvc) || string.IsNullOrWhiteSpace(expiryDate))
                    throw new ArgumentNullException("Ви нічого не вводили");

                if (!long.TryParse(number, out _) || number.Length < 13 || number.Length > 19)
                    throw new ArgumentException("Неправильний формат номера картки");

                if (!int.TryParse(cvc, out _) || cvc.Length != 3)
                    throw new ArgumentException("CVC код повинен складатися з 3 цифр");

                this.number = number;
                this.pib = pib;
                this.cvc = cvc;
                this.expiryDate = expiryDate;
            }
            catch (ArgumentNullException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Сталася невідома помилка: " + ex.Message);
            }
        }

        public void show()
        {
            Console.WriteLine($"Номер картки: {number}");
            Console.WriteLine($"ПІБ: {pib}");
            Console.WriteLine($"CVC: {cvc}");
            Console.WriteLine($"Термін дії: {expiryDate}");
        }
    }
}
