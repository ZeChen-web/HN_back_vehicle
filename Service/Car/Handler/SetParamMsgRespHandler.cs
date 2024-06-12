using DotNetty.Transport.Channels;
using HybirdFrameworkCore.Autofac.Attribute;
using log4net;
using Newtonsoft.Json;
using Service.Car.Msg.Car.Resp;
using Service.Car.Server;

namespace Service.Car.Handler;

/// <summary>
///
/// </summary>
[Order(8)]
[Scope("InstancePerDependency")]
public class SetParamMsgRespHandler : SimpleChannelInboundHandler<SetParamMsgResp>, IBaseHandler
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(SetParamMsgRespHandler));
    /// <summary>
    ///
    /// </summary>
    /// <param name="ctx"></param>
    /// <param name="msg"></param>
    /// <exception cref="NotImplementedException"></exception>
    protected override void ChannelRead0(IChannelHandlerContext ctx, SetParamMsgResp msg)
    {
        Log.Info($"receive SetParamMsgResp = {JsonConvert.SerializeObject(msg)}");
        CarServerMgr.CarServer.SetParamMsgPair.SetResp(msg);
    }
}
