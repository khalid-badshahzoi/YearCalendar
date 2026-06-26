using System;
using System.Collections.Generic;

namespace YearCalendar
{
    interface ILeapYearStrategy
    {
        bool IsLeapYear(int year);
    }

    class GregorianLeapYearStrategy : ILeapYearStrategy
    {
        public bool IsLeapYear(int year)
        {
            if (year % 400 == 0)
                return true;

            if (year % 100 == 0)
                return false;

            return year % 4 == 0;
        }
    }

    class Month
    {
        public string Name { get; }
        public int Days { get; }

        public Month(string name, int days)
        {
            Name = name;
            Days = days;
        }
    }

    class CalendarGenerator
    {
        private readonly ILeapYearStrategy leapYearStrategy;

        public CalendarGenerator(ILeapYearStrategy strategy)
        {
            leapYearStrategy = strategy;
        }

        public void DisplayCalendar(int year)
        {
            bool isLeap = leapYearStrategy.IsLeapYear(year);

            Console.WriteLine("\n=====================================");
            Console.WriteLine($"        CALENDAR - {year}");
            Console.WriteLine("=====================================");

            Console.WriteLine(
                isLeap
                    ? "Leap Year (February = 29 days)"
                    : "Not a Leap Year (February = 28 days)"
            );

            foreach (Month month in GetMonths(year))
            {
                PrintMonth(year, month);
            }
        }

        private List<Month> GetMonths(int year)
        {
            int febDays =
                leapYearStrategy.IsLeapYear(year) ? 29 : 28;

            return new List<Month>
            {
                new Month("January", 31),
                new Month("February", febDays),
                new Month("March", 31),
                new Month("April", 30),
                new Month("May", 31),
                new Month("June", 30),
                new Month("July", 31),
                new Month("August", 31),
                new Month("September", 30),
                new Month("October", 31),
                new Month("November", 30),
                new Month("December", 31)
            };
        }

        private void PrintMonth(int year, Month month)
        {
            int monthNumber =
                DateTime.ParseExact(month.Name, "MMMM", null).Month;

            int firstDay =
                (int)new DateTime(year, monthNumber, 1).DayOfWeek;

            Console.WriteLine();
            Console.WriteLine($" {month.Name} ");
            Console.WriteLine("Sun Mon Tue Wed Thu Fri Sat");

            PrintLeadingSpaces(firstDay);
            PrintDates(month.Days, firstDay);

            Console.WriteLine();
        }

        private void PrintLeadingSpaces(int count)
        {
            for (int i = 0; i < count; i++)
            {
                Console.Write("    ");
            }
        }

        private void PrintDates(int totalDays, int startDay)
        {
            int currentPosition = startDay;

            for (int day = 1; day <= totalDays; day++)
            {
                Console.Write($"{day,3} ");

                currentPosition++;

                if (currentPosition == 7)
                {
                    Console.WriteLine();
                    currentPosition = 0;
                }
            }

            Console.WriteLine();
        }
    }

    class Program
    {
        static void Main()
        {
            Console.Write("Enter a year: ");

            if (!int.TryParse(Console.ReadLine(), out int year))
            {
                Console.WriteLine("Invalid input!");
                return;
            }

            ILeapYearStrategy strategy =
                new GregorianLeapYearStrategy();

            CalendarGenerator generator =
                new CalendarGenerator(strategy);

            generator.DisplayCalendar(year);

            Console.WriteLine("\nPress any key to exit");
            Console.ReadKey();
        }
    }
}