using HybirdFrameworkCore.Autofac.Attribute;

namespace Service.Car.Msg.Host.Resp;

public class ElecMsgResp : BaseMsg
{
    /// <summary>
    /// 0：成功；1：失败
    /// </summary>
    [Property(248, 8)] public byte Result { get; set; }

    /// <summary>
    /// 0：成功；1：失败
    /// </summary>
    /// <param name="result"></param>
    public ElecMsgResp(byte result)
    {
        this.Result = result;
    }
}