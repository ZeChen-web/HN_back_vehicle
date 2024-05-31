namespace HybirdFrameworkCore.Winform;

[AttributeUsage(AttributeTargets.Property)]
public class ModelBindControlAttribute : System.Attribute
{
    private readonly string ModelName;

    public ModelBindControlAttribute(string name)
    {
        ModelName = name;
    }

    public string GetModelName()
    {
        return ModelName;
    }
}

[AttributeUsage(AttributeTargets.Property)]
public class NoEditAttribute : System.Attribute
{
    private readonly string ModelName;

    public NoEditAttribute(string name)
    {
        ModelName = name;
    }

    public string GetModelName()
    {
        return ModelName;
    }
}