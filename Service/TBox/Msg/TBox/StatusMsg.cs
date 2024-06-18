using HybirdFrameworkCore.Autofac.Attribute;

namespace Service.TBox.Msg.TBox;

public class StatusMsg : BaseMsg
{
    [Property(32,4)]
    public byte Gear { get; set; }
    [Property(36,2)]
    public byte Break { get; set; }
    [Property(38,2)]
    public byte Keys { get; set; }
    [Property(40,2)]
    public byte MainRelay { get; set; }
    [Property(42,2)]
    public byte CarType { get; set; }
    [Property(44,2)]
    public byte Solenoid { get; set; }
    [Property(46,2)]
    public byte Online { get; set; }
    [Property(48,2)]
    public byte WifiError { get; set; }
}
