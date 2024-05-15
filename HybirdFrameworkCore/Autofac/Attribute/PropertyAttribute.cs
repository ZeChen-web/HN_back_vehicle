namespace HybirdFrameworkCore.Autofac.Attribute;

public class PropertyAttribute : System.Attribute
{
    public readonly int Length;
    public readonly double Offset;
    public readonly int Round;
    public readonly double Scale;
    public readonly int Start;
    public readonly PropertyReadConstant Type;

    public PropertyAttribute(int start, int length, PropertyReadConstant type = PropertyReadConstant.Bit,
        double scale = 1, int round = 0, double offset = 0)
    {
        Start = start;
        Length = length;
        Type = type;
        Scale = scale;
        Round = round;
        Offset = offset;
    }
}

public enum PropertyReadConstant
{
    Bit,
    Byte
}