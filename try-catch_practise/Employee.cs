using System;
using System.Collections.Generic;
using System.Text;

namespace try_catch_practise
{
    internal class Employee
    {
        static public (int, string) calcSalary(int daySalary, int daysWorked)
        {
            try
            {
                if (daySalary < 0)
                    throw new ArgumentException("Денні заробітні плати не можуть бути від'ємними");
                if (daysWorked < 0)
                    throw new ArgumentException("Кількість робочих днів не може бути від'ємною");
                int totalSalary = daySalary * daysWorked;
                return (totalSalary, "Фіксована ставка");
            }
            catch (ArgumentException ex)
            {
                return (0, ex.Message);
            }
            catch (Exception ex)
            {
                return (0, "Сталася невідома помилка: " + ex.Message);
            }
        }

        static public (int, string) calcSalary(int hoursWorked, int hourlyRate, int bonus)
        {
            try
            {
                if (hoursWorked < 0)
                    throw new ArgumentException("Кількість відпрацьованих годин не може бути від'ємною");
                if (hourlyRate < 0)
                    throw new ArgumentException("Почасова ставка не може бути від'ємною");
                if (bonus < 0)
                    throw new ArgumentException("Бонус не може бути від'ємним");

                int totalSalary = hoursWorked * hourlyRate + bonus;
                return (totalSalary, "Почасова ставка з урахуванням премії");
            }
            catch (ArgumentException ex)
            {
                return (0, ex.Message);
            }
            catch (Exception ex)
            {
                return (0, "Сталася невідома помилка: " + ex.Message);
            }
        }
    }
}
