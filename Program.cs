using System;
namespace BTTH2;
class Program
{
    static void Main()
    {
        Console.WriteLine("Nhap thang: ");
        int month = int.Parse(Console.ReadLine());
        Console.WriteLine("Nhap nam: ");
        int year = int.Parse(Console.ReadLine());

        Console.WriteLine($"\nMonth: {month:D2}/{year}");
        Console.WriteLine("Sun Mon Tue Wed Thu Fri Sat");

        DateTime FirstDay = new DateTime(year, month, 1);
        int DayinMonth = DateTime.DaysInMonth(year, month);

        int StartDay = (int)FirstDay.DayOfWeek;

        for (int i = 0; i < StartDay; i++) Console.Write("    ");
        for (int day = 1; day < DayinMonth; day++)
        {
            Console.Write($"{day,3} ");
            if ((day + StartDay) % 7 == 0) Console.WriteLine();
        }

        Console.WriteLine();
    }
}
