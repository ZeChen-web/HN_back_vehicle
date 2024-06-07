using HybirdFrameworkCore.Autofac.Attribute;

namespace Service.TBox.Msg.TBox;

public class BatteryInfo1 : BaseMsg
{
    [Property(80, 4)] public byte TypeCode { get; set; }

    [Property(84, 8)] public byte Reserved1 { get; set; }

    [Property(88, 16, scale: 0.1, round: 1)]
    public float Soe { get; set; }
}
