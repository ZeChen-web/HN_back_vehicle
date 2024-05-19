using HybirdFrameworkCore.Autofac.Attribute;

namespace Service.Car.Msg.Car.Resp;

public class SetParamMsgResp : BaseMsg
{
    
    
    /// <summary>
    /// 0：成功；1：失败
    /// </summary>
    [Property(248, 8)] public byte Result { get; set; }
}