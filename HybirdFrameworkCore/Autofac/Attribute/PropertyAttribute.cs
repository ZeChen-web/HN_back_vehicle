namespace HybirdFrameworkCore.Autofac.Attribute;

public class PropertyAttribute : System.Attribute
{
    public readonly int Start;
    public readonly int Length;
    public readonly PropertyReadConstant Type;
    public readonly double Scale;
    public readonly double Offset;

    public PropertyAttribute(int start, int length, PropertyReadConstant type = PropertyReadConstant.Bit,
        double scale = 1, double offset = 0)
    {
        this.Start = start;
        this.Length = length;
        this.Type = type;
        this.Scale = scale;
        this.Offset = offset;
    }
}

public enum PropertyReadConstant
{
    Bit,
    Byte
}