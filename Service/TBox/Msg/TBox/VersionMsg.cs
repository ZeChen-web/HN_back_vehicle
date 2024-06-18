using HybirdFrameworkCore.Autofac.Attribute;

namespace Service.TBox.Msg.TBox;

public class VersionMsg : BaseMsg
{
    [Property(32, 8)] public byte SoftR { get; set; }
    [Property(40, 8)] public byte SoftB { get; set; }
    [Property(48, 8)] public byte HardV { get; set; }
    [Property(56, 8)] public byte HardB { get; set; }
}
