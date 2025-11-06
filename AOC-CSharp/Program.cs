// See https://aka.ms/new-console-template for more information

using System.Reflection;
using _2020.Solutions;

namespace _2020
{
    static class Program
    {
        static void Main(string[] args)
        {
            List<string> desiredToRun = ["1","2","3","4","5","6","7","8","9","10","11"];
            var individualDayTypes = Assembly.GetExecutingAssembly()
                .GetTypes()
                .Where(t => t.IsClass && !t.IsAbstract && t.IsSubclassOf(typeof(Solution)))
                .OrderBy(t => ((Solution)Activator.CreateInstance(t)).DayInt());


            foreach (var dayType in individualDayTypes)
            {
                
                var dayInstance = (Solution)Activator.CreateInstance(dayType);
                if (desiredToRun.Contains(dayInstance.Day))
                {
                    Console.WriteLine($"=== DAY {dayInstance.Day} ===");
                    dayInstance.Solve();
                    Console.WriteLine();
                }

                else
                {
                    Console.WriteLine($"=== SKIPPING DAY {dayInstance.Day} ===");
                }

            }
        }
    }
}