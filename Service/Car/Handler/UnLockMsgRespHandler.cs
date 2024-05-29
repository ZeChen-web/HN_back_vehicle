using DotNetty.Transport.Channels;
using HybirdFrameworkCore.Autofac.Attribute;
using Service.Car.Msg.Car.Resp;
using Service.Car.Server;

namespace Service.Car.Handler;

/// <summary>
/// 
/// </summary>
[Order(8)]
[Scope("InstancePerDependency")]
public class UnLockMsgRespHandler : SimpleChannelInboundHandler<UnLockMsgResp>, IBaseHandler
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="ctx"></param>
    /// <param name="msg"></param>
    /// <exception cref="NotImplementedException"></exception>
    protected override void ChannelRead0(IChannelHandlerContext ctx, UnLockMsgResp msg)
    {
        CarServerMgr.CarServer.Connected = true;
        CarServerMgr.CarServer.UnLockMsgPair.SetResp(msg);
    }
}