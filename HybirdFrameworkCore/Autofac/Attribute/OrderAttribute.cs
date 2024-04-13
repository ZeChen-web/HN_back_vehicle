namespace HybirdFrameworkCore.Autofac.Attribute;

public class OrderAttribute : System.Attribute
{
    public readonly int Order;

    public OrderAttribute(int order = 0)
    {
        this.Order = order;
    }
}