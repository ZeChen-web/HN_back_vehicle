using HybirdFrameworkCore.Autofac.Attribute;

namespace Service.Car.Msg.Host.Req;

public class LockMsg : BaseMsg
{
    /// <summary>
    /// </summary>
    [Property(248, 8)]
    public byte Command { get; set; } = 0x55;
}