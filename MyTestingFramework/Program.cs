using System;
using System.Reflection;
using System.Threading.Tasks;
using MyTestingFramework.Runner;

namespace MyTestingFramework;

class Program
{
    static async Task Main(string[] args)
    {
        var assembly = Assembly.GetExecutingAssembly();
        var executor = new TestExecutor();

        Console.WriteLine("Начинаем нагрузочное тестирование...");
        
        await executor.RunTestsParallelAsync(assembly, maxParallelism: 10);

        Console.WriteLine("\nТестирование завершено.");
        Console.ReadKey();
    }
}