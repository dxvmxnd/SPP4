using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using MyTestingFramework.Framework;

namespace MyTestingFramework.Runner;

public class TestExecutor
{
    private readonly object _consoleLock = new(); // Для синхронизации записи в консоль
    private int _passed = 0;
    private int _failed = 0;
    private int _skipped = 0;

    public async Task RunTestsParallelAsync(Assembly assembly, int maxParallelism)
    {
        // сброс счетчиков
        _passed = 0; _failed = 0; _skipped = 0;

        // сбор всехметодов
        var testMethods = assembly.GetTypes()
            .Where(t => t.GetCustomAttribute<MyTestClassAttribute>() != null)
            .SelectMany(t => t.GetMethods())
            .Where(m => m.GetCustomAttribute<MyTestAttribute>() != null)
            .ToList();

        Console.WriteLine($"=== Запуск {testMethods.Count} тестов ===");
        Console.WriteLine($"Макс. потоков (MaxDegreeOfParallelism): {maxParallelism}\n");
        
        var sw = Stopwatch.StartNew();

        // Семафор ограничивает количество одновременно запущенных задач
        using var semaphore = new SemaphoreSlim(maxParallelism);
        var tasks = new List<Task>();

        foreach (var method in testMethods)
        {
            var testCases = method.GetCustomAttributes<MyTestCaseAttribute>().ToList();
            
            
            if (!testCases.Any())
            {
                tasks.Add(RunWithSemaphore(method, null, semaphore));
            }
            else
            {
                foreach (var tc in testCases)
                {
                    tasks.Add(RunWithSemaphore(method, tc.Args, semaphore));
                }
            }
        }

        await Task.WhenAll(tasks);
        sw.Stop();

        Console.WriteLine("\n=====================================");
        Console.WriteLine($"Итог: Пройдено: {_passed}, Провалено: {_failed}, Пропущено: {_skipped}");
        Console.WriteLine($"ОБЩЕЕ ВРЕМЯ: {sw.ElapsedMilliseconds} мс");
        Console.WriteLine("=====================================");
    }

    private async Task RunWithSemaphore(MethodInfo method, object[]? args, SemaphoreSlim semaphore)
    {
        await semaphore.WaitAsync(); //занятие слота в потоке
        try
        {
            await ExecuteTestMethod(method, args);
        }
        finally
        {
            semaphore.Release(); // освьобождение
        }
    }

    private async Task ExecuteTestMethod(MethodInfo method, object[]? args)
    {
        var attr = method.GetCustomAttribute<MyTestAttribute>()!;
        if (attr.Skip)
        {
            Interlocked.Increment(ref _skipped);
            SafePrint($"  [SKIP] {method.Name}", ConsoleColor.Yellow);
            return;
        }

        var type = method.DeclaringType!;
        object? instance = Activator.CreateInstance(type);
        
        var before = type.GetMethods().FirstOrDefault(m => m.GetCustomAttribute<MyBeforeAttribute>() != null);
        var after = type.GetMethods().FirstOrDefault(m => m.GetCustomAttribute<MyAfterAttribute>() != null);
        var timeoutAttr = method.GetCustomAttribute<MyTimeoutAttribute>();

        try
        {
            before?.Invoke(instance, null);

            // Создаем задачу для выполнения теста
            Task testTask = Task.Run(async () => 
            {
                var result = method.Invoke(instance, args);
                if (result is Task t) await t;
            });
            
            if (timeoutAttr != null)
            {
                var delayTask = Task.Delay(timeoutAttr.Milliseconds);
                var completedTask = await Task.WhenAny(testTask, delayTask);
                
                if (completedTask == delayTask)
                    throw new TimeoutException($"Тест не уложился в {timeoutAttr.Milliseconds} мс");
            }
            
            await testTask; // ожидание завершения теста
            after?.Invoke(instance, null);

            Interlocked.Increment(ref _passed);
            SafePrint($"  [PASS] {method.Name} {(args != null ? string.Join(",", args) : "")}", ConsoleColor.Green);
        }
        catch (Exception ex)
        {
            Interlocked.Increment(ref _failed);
            var realMessage = ex.InnerException?.Message ?? ex.Message;
            SafePrint($"  [FAIL] {method.Name} -> {realMessage}", ConsoleColor.Red);
        }
    }

    private void SafePrint(string message, ConsoleColor color)
    {
        lock (_consoleLock)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(message);
            Console.ResetColor();
        }
    }
}