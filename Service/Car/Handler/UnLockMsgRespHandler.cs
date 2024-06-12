using DotNetty.Transport.Channels;
using HybirdFrameworkCore.Autofac.Attribute;
using log4net;
using Newtonsoft.Json;
using Service.Car.Msg.Car.Resp;
using Service.Car.Msg.Host.Req;
using Service.Car.Server;

namespace Service.Car.Handler;

/// <summary>
///
/// </summary>
[Order(8)]
[Scope("InstancePerDependency")]
public class UnLockMsgRespHandler : SimpleChannelInboundHandler<UnLockMsgResp>, IBaseHandler
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(UnLockMsgRespHandler));

    /// <summary>
    ///
    /// </summary>
    /// <param name="ctx"></param>
    /// <param name="msg"></param>
    /// <exception cref="NotImplementedException"></exception>
    protected override void ChannelRead0(IChannelHandlerContext ctx, UnLockMsgResp msg)
    {
        UnLockMsg? unLockMsg = CarServerMgr.CarServer.UnLockMsgPair.Req;
        Log.Info($"receive UnLockMsgResp = {JsonConvert.SerializeObject(msg)} unLockMsg={JsonConvert.SerializeObject(unLockMsg)}");
        if (unLockMsg != null && unLockMsg.CarNo == msg.CarNo)
        {
            CarServerMgr.CarServer.UnLockMsgPair.SetResp(msg);
        }
    }
}
