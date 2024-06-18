using DotNetty.Transport.Channels;
using HybirdFrameworkCore.Autofac.Attribute;
using log4net;
using Newtonsoft.Json;
using Service.TBox.Msg.TBox;
using Service.TBox.Server;

namespace Service.TBox.Handler;

[Order(8)]
[Scope("InstancePerDependency")]
public class VinMsgHandler : SimpleChannelInboundHandler<VinMsg>, IBaseHandler
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(VinMsgHandler));

    protected override void ChannelRead0(IChannelHandlerContext ctx, VinMsg msg)
    {
        Log.Info($"receive VinMsg={JsonConvert.SerializeObject(msg)}");
        var server = TBoxServerMgr.Server;
        if (server != null) server.VinMsgs[msg.Seq-1] = msg;
    }
}
