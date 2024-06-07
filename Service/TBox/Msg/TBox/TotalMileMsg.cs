using HybirdFrameworkCore.Autofac.Attribute;

namespace Service.TBox.Msg.TBox;

public class TotalMileMsg : BaseMsg
{
    [Property(80, 32)] public double TotalMile { get; set; }
}
