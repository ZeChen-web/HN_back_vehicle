using HybirdFrameworkCore.Autofac.Attribute;

namespace Service.TBox.Msg.TBox;

public class BatteryThreeSn : BaseMsg
{
    [Property(32, 8)] public byte CheckSum { get; set; }
    [Property(40, 5)] public byte Length { get; set; }
    [Property(45, 3)] public byte Factory { get; set; }
    [Property(48, 8)] public byte Sn1 { get; set; }
    [Property(56, 8)] public byte Sn2 { get; set; }
    [Property(64, 8)] public byte Sn3 { get; set; }
    [Property(72, 8)] public byte Sn4 { get; set; }
    [Property(80, 8)] public byte Sn5 { get; set; }
    [Property(88, 8)] public byte Sn6 { get; set; }
}
