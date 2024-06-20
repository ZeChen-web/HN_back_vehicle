using DotNetty.Transport.Channels;
using HybirdFrameworkCore.Autofac.Attribute;
using log4net;
using Newtonsoft.Json;
using Service.TBox.Msg.TBox;
using Service.TBox.Server;

namespace Service.TBox.Handler;

[Order(8)]
[Scope("InstancePerDependency")]
public class SocMsgHandler : SimpleChannelInboundHandler<SocMsg>, IBaseHandler
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(SocMsgHandler));

    protected override void ChannelRead0(IChannelHandlerContext ctx, SocMsg msg)
    {
        Log.Info($"receive SocMsg={JsonConvert.SerializeObject(msg)}");
        var server = TBoxServerMgr.Server;
        if (server != null) server.SocMsg = msg;
    }
}
