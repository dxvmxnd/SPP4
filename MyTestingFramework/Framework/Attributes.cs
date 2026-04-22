using System;

namespace MyTestingFramework.Framework;

[AttributeUsage(AttributeTargets.Class)]
public class MyTestClassAttribute : Attribute { }

[AttributeUsage(AttributeTargets.Method)]
public class MyTestAttribute : Attribute
{
    public string Description { get; set; } = string.Empty;
    public int Priority { get; set; } = 0;
    public bool Skip { get; set; } = false;

    public MyTestAttribute() { }
    public MyTestAttribute(string description) => Description = description;
}

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
public class MyTestCaseAttribute : Attribute
{
    public object[] Args { get; }
    public MyTestCaseAttribute(params object[] args) => Args = args;
}

[AttributeUsage(AttributeTargets.Method)]
public class MyBeforeAttribute : Attribute { }

[AttributeUsage(AttributeTargets.Method)]
public class MyAfterAttribute : Attribute { }

// новый атрибут MyTimeout
[AttributeUsage(AttributeTargets.Method)]
public class MyTimeoutAttribute : Attribute
{
    public int Milliseconds { get; }
    public MyTimeoutAttribute(int milliseconds) => Milliseconds = milliseconds;
}