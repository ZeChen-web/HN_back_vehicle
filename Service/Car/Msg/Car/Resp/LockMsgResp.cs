using HybirdFrameworkCore.Autofac.Attribute;

namespace Service.Car.Msg.Car.Resp;

public class LockMsgResp : BaseMsg
{
    /// <summary>
    /// 0、加锁成功；1、加锁失败；2、车架号不匹配；FF、 异常
    /// </summary>
    [Property(248, 8)]
    public byte Result { get; set; }
}