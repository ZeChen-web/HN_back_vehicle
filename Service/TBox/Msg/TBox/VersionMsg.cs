using HybirdFrameworkCore.Autofac.Attribute;

namespace Service.TBox.Msg.TBox;

public class VersionMsg : BaseMsg
{
    [Property(80, 8)] public byte SoftR { get; set; }
    [Property(88, 8)] public byte SoftB { get; set; }
    [Property(96, 8)] public byte HardV { get; set; }
    [Property(104, 8)] public byte HardB { get; set; }
}
