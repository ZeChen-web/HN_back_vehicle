namespace HybirdFrameworkCore.Autofac.Attribute;

public class OrderAttribute : System.Attribute
{
    public readonly int Order;

    public OrderAttribute(int order)
    {
        this.Order = order;
    }
}