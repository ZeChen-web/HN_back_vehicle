namespace HybirdFrameworkCore.Autofac.Attribute;

public class ScopeAttribute : System.Attribute
{
    public readonly string Scope;

    /// <summary>
    /// 向容器注入bean，默认单例模式
    /// </summary>
    /// <param name="scope"></param>
    public ScopeAttribute(string scope = "SingleInstance")
    {
        Scope = scope;
    }
}

public static class ScopeConst
{
    public static readonly string InstancePerLifetimeScope = "InstancePerLifetimeScope";
    public static readonly string SingleInstance = "SingleInstance";
    public static readonly string InstancePerDependency = "InstancePerDependency";
}