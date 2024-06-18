using HybirdFrameworkCore.Autofac.Attribute;

namespace Service.TBox.Msg.TBox;

public class BatteryInfo1 : BaseMsg
{
    [Property(32, 4)] public byte TypeCode { get; set; }

    [Property(36, 8)] public byte Reserved1 { get; set; }

    [Property(44, 16, scale: 0.1, round: 1)]
    public float Soe { get; set; }
}
