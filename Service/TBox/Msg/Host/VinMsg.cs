using HybirdFrameworkCore.Autofac.Attribute;

namespace Service.TBox.Msg.Host;

public class VinMsg : BaseMsg
{
    
    [Property(32, 8)] public byte Seq { get; set; }
    [Property(40, 8)] public byte B2 { get; set; }
    [Property(48, 8)] public byte B3 { get; set; }
    [Property(56, 8)] public byte B4 { get; set; }
    [Property(64, 8)] public byte B5 { get; set; }
    [Property(72, 8)] public byte B6 { get; set; }
    [Property(80, 8)] public byte B7 { get; set; }
    [Property(88, 8)] public byte B8 { get; set; }

    public VinMsg()
    {
        Id = 0x18E1F3D1;
    }
}
