using System.Net.Http.Headers;
using System.Runtime.InteropServices;

namespace try_catch_practise
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // ==================================
            // |             TASK 1             |
            // ==================================
            //Console.Write("Введіть рядок (0-9): ");
            //string? line = Console.ReadLine();

            //try
            //{
            //    int number = checked(int.Parse(line));
            //    Console.WriteLine("Успішно перетворено на число (int): " + number);
            //}
            //catch (NullReferenceException)
            //{
            //    Console.WriteLine("Ви нічого не вводили");
            //}
            //catch(FormatException)
            //{
            //    Console.WriteLine("Неправильний формат");
            //}
            //catch (OverflowException)
            //{
            //    Console.WriteLine("Число завелике");
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine(ex.Message);
            //}


            // ==================================
            // |             TASK 2             |
            // ==================================
            //Console.Write("Введіть послідовність 0 та 1 розміром до 32: ");
            //string? str = Console.ReadLine();

            //try
            //{
            //    if (string.IsNullOrWhiteSpace(str)) throw new ArgumentNullException();
            //    string bitCode = str.Replace(" ", "");
            //    int number = Convert.ToInt32(bitCode, 2);
            //    Console.WriteLine("Число успішно перетворено до десяткового: " + number);
            //}
            //catch (ArgumentNullException)
            //{
            //    Console.WriteLine("Ви нічого не вводили");
            //}
            //catch (FormatException)
            //{
            //    Console.WriteLine("Неправильний формат");
            //}
            //catch (OverflowException)
            //{
            //    Console.WriteLine("Число завелике");
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine(ex.Message);
            //}


            // ==================================
            // |             TASK 3             |
            // ==================================
            //CreditCard card1 = new CreditCard("1234567890123456", "Іванов Іван Іванович", "123", "12/25", 1500);
            //CreditCard card2 = new CreditCard("9876543210987654", "Петров Петро Петрович", "456", "06/24", 2000);
            //card1.show();
            //card2.show();

            //card1 -= 500;
            //card2 += 500;
            //card1.show();
            //card2.show();

            //Console.WriteLine("Порівняння карток:");
            //Console.WriteLine($"Картка 1 > Картка 2: {card1 > card2}");
            //Console.WriteLine($"Картка 1 < Картка 2: {card1 < card2}");
            //Console.WriteLine($"Картка 1 == Картка 2: {card1 == card2}");
            //Console.WriteLine($"Картка 1 != Картка 2: {card1 != card2}");
            //Console.WriteLine($"Картка 1 Equals Картка 2: {card1.Equals(card2)}");

            // ==================================
            // |             TASK 4             |
            // ==================================
            //try
            //{
            //    Console.Write("Введіть вираз (лише числа та оператор *): ");
            //    string? expression = Console.ReadLine();
            //    if(string.IsNullOrWhiteSpace(expression)) throw new ArgumentNullException();

            //    int product = 1;
            //    string num = "";
            //    foreach(char digit in expression)
            //    {
            //        if(char.IsDigit(digit))
            //            num += digit;
            //        else if (digit == '*')
            //        {
            //            if (string.IsNullOrEmpty(num)) throw new FormatException();
            //            product = checked(product * int.Parse(num));
            //            num = "";
            //        }
            //        else
            //            throw new FormatException();
            //    }
            //    if (string.IsNullOrEmpty(num)) throw new FormatException();
            //    product = checked(product * int.Parse(num));
            //    Console.WriteLine("Результат: " + product);
            //}
            //catch(ArgumentNullException)
            //{
            //    Console.WriteLine("Ви нічого не ввели");
            //}
            //catch(FormatException)
            //{
            //    Console.WriteLine("Неправильний формат");
            //}
            //catch(OverflowException)
            //{
            //    Console.WriteLine("Число завелике");
            //}
            //catch(Exception ex)
            //{
            //    Console.WriteLine(ex.Message);
            //}

            // ==================================
            // |             TASK 5             |
            // ==================================
            //Console.WriteLine("Варіант 1: Фіксована ставка (1000 грн/день, 20 днів)");
            //var (salary1, description1) = Employee.calcSalary(1000, 20);
            //Console.WriteLine($"Зарплата: {salary1}, Опис: {description1}");

            //Console.WriteLine("Варіант 2: Почасова ставка з урахуванням премії (8 годин, 100 грн/год, 500 грн премії)");
            //var (salary2, description2) = Employee.calcSalary(8, 100, 500);
            //Console.WriteLine($"Зарплата: {salary2}, Опис: {description2}");
        }
    }
}
