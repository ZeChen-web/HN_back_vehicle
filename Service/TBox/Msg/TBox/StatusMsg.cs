using HybirdFrameworkCore.Autofac.Attribute;

namespace Service.TBox.Msg.TBox;

public class StatusMsg : BaseMsg
{
    [Property(80,4)]
    public byte Gear { get; set; }
    [Property(84,2)]
    public byte Break { get; set; }
    [Property(86,2)]
    public byte Keys { get; set; }
    [Property(88,2)]
    public byte MainRelay { get; set; }
    [Property(90,2)]
    public byte CarType { get; set; }
    [Property(92,2)]
    public byte Solenoid { get; set; }
    [Property(94,2)]
    public byte Online { get; set; }
    [Property(96,2)]
    public byte WifiError { get; set; }
}
