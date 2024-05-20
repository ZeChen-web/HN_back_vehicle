using HybirdFrameworkCore.Autofac.Attribute;

namespace Service.Car.Msg.Car.Resp;

public class UnLockMsgResp : BaseMsg
{
    /// <summary>
    /// 0、解锁成功；1、非 ACC OFF 状态；2、车架号不匹配；3、 解锁失败；FF、异常
    /// </summary>
    [Property(248, 8)]
    public byte Result { get; set; }
}