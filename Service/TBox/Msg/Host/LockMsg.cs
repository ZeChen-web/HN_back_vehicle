using HybirdFrameworkCore.Autofac.Attribute;

namespace Service.TBox.Msg.Host;

public class LockMsg : BaseMsg
{
    /// <summary>
    ///  0：断开连接  1：加锁  2：解锁  3：无效
    /// </summary>
    [Property(32, 2)]
    public byte Lock { get; set; }

    public LockMsg(byte @lock)
    {
        Id = 0x1880D0F3;
        Lock = @lock;
    }
}
