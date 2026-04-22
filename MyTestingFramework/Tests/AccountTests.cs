using System;
using System.Threading.Tasks;
using MyTestingFramework.Framework;
using MyTestingFramework.BusinessLogic;

namespace MyTestingFramework.Tests;

[MyTestClass]
public class AccountTests
{
    private BankAccount _account;

    [MyBefore]
    public void Setup()
    {
        _account = new BankAccount("Test User", 1000);
    }

    // Параметризованный тест, который создаст 50 запусков.
    // Каждый запуск имитирует работу разной длительности.
    [MyTestCase(1)] [MyTestCase(2)] [MyTestCase(3)] [MyTestCase(4)] [MyTestCase(5)]
    [MyTestCase(6)] [MyTestCase(7)] [MyTestCase(8)] [MyTestCase(9)] [MyTestCase(10)]
    [MyTestCase(11)] [MyTestCase(12)] [MyTestCase(13)] [MyTestCase(14)] [MyTestCase(15)]
    [MyTestCase(16)] [MyTestCase(17)] [MyTestCase(18)] [MyTestCase(19)] [MyTestCase(20)]
    [MyTestCase(21)] [MyTestCase(22)] [MyTestCase(23)] [MyTestCase(24)] [MyTestCase(25)]
    [MyTestCase(26)] [MyTestCase(27)] [MyTestCase(28)] [MyTestCase(29)] [MyTestCase(30)]
    [MyTestCase(31)] [MyTestCase(32)] [MyTestCase(33)] [MyTestCase(34)] [MyTestCase(35)]
    [MyTestCase(36)] [MyTestCase(37)] [MyTestCase(38)] [MyTestCase(39)] [MyTestCase(40)]
    [MyTestCase(41)] [MyTestCase(42)] [MyTestCase(43)] [MyTestCase(44)] [MyTestCase(45)]
    [MyTestCase(46)] [MyTestCase(47)] [MyTestCase(48)] [MyTestCase(49)] [MyTestCase(50)]
    [MyTest(Description = "Массовый нагрузочный тест")]
    public async Task MassLoadTest(int iteration)
    {
        // рандомная задержка от 0.1 до 1 сек
        var randomDelay = new Random().Next(100, 1000);
        await Task.Delay(randomDelay);
        
        _account.Deposit(iteration);
        MyAssert.GreaterThan((int)_account.Balance, 1000);
    }

    [MyTest(Description = "Очень долгий тест №1 (5 секунд)")]
    public async Task ExtraLongTest1()
    {
        await Task.Delay(5000);
        MyAssert.IsTrue(true);
    }

    [MyTest(Description = "Очень долгий тест №2 (3 секунды)")]
    public async Task ExtraLongTest2()
    {
        await Task.Delay(3000);
        MyAssert.IsNotNull(_account);
    }

    [MyTest(Description = "Тест на мгновенный провал")]
    public void QuickFail()
    {
        MyAssert.AreEqual(1, 2);
    }

    [MyTest(Description = "Тест с таймаутом")]
    [MyTimeout(1000)]
    public async Task FastTimeoutTest()
    {
        await Task.Delay(1000); 
    }
}