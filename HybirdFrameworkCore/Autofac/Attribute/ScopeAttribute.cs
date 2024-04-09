namespace HybirdFrameworkCore.Autofac.Attribute;

public class ScopeAttribute : System.Attribute
{
    public readonly string Scope;

    public ScopeAttribute(string scope)
    {
        this.Scope = scope;
    }
}

public static class ScopeConst
{
    public static readonly string InstancePerLifetimeScope = "InstancePerLifetimeScope";
    public static readonly string SingleInstance = "SingleInstance";
    public static readonly string InstancePerDependency = "InstancePerDependency";
}