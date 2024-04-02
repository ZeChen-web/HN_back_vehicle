namespace HybirdFrameworkCore.Autofac.Attribute;

public class ScopeAttribute : System.Attribute
{
    
    public string scope;

    public ScopeAttribute(string scope)
    {
        this.scope = scope;
    }
}

public class ScopeConst
{
    public static readonly string InstancePerLifetimeScope = "InstancePerLifetimeScope" ;
    public static readonly string SingleInstance = "SingleInstance";
    public static readonly string InstancePerDependency = "InstancePerDependency";
}