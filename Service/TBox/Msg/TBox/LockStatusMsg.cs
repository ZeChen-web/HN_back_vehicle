using HybirdFrameworkCore.Autofac.Attribute;

namespace Service.TBox.Msg.TBox;

public class LockStatusMsg : BaseMsg
{
    /// <summary>
    /// 0：未解锁未上锁
    /// 1：解锁成功 
    /// 2：上锁成功 
    /// 3：无效数据
    /// </summary>
    [Property(32, 2)] public byte LockStatus { get; set; }
}
