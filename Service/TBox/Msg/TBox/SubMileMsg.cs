using HybirdFrameworkCore.Autofac.Attribute;

namespace Service.TBox.Msg.TBox;

public class SubMileMsg : BaseMsg
{
    [Property(80, 32)] public double SubMile { get; set; }
}
