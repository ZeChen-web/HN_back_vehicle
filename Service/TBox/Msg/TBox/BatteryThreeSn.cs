using HybirdFrameworkCore.Autofac.Attribute;

namespace Service.TBox.Msg.TBox;

public class BatteryThreeSn : BaseMsg
{
    [Property(80, 8)] public byte CheckSum { get; set; }
    [Property(91, 5)] public byte Length { get; set; }
    [Property(88, 3)] public byte Factory { get; set; }
    [Property(96, 8)] public byte Sn1 { get; set; }
    [Property(104, 8)] public byte Sn2 { get; set; }
    [Property(112, 8)] public byte Sn3 { get; set; }
    [Property(120, 8)] public byte Sn4 { get; set; }
    [Property(128, 8)] public byte Sn5 { get; set; }
    [Property(136, 8)] public byte Sn6 { get; set; }
}
