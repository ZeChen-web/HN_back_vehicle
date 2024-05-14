using DotNetty.Transport.Channels;
using HybirdFrameworkCore.Autofac.Attribute;
using HybirdFrameworkDriver.Session;
using HybirdFrameworkServices.Charger.Msg.Charger.Resp;
using log4net;

namespace HybirdFrameworkServices.Charger.Handler
{
    /// <summary>
    /// 接收到鉴权帧
    /// <code>
    /// 1，保存日志到log
    /// 2，从SessionMgr中取目的地址，解析后写入ChargerManager
    /// 3，保存鉴权状态和充电状态
    /// </code>
    /// </summary>
    [Order(8)]
    [Scope("InstancePerDependency")]
    public class AuthResHandler : SimpleChannelInboundHandler<AuthRes>, IBaseHandler
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(AuthResHandler));

        protected override void ChannelRead0(IChannelHandlerContext ctx, AuthRes msg)
        {
            int sn = (int)SessionMgr.GetAttrByKey(ctx.Channel.Id.ToString(), "charger_sn");
            Log.Info($"receive {msg} from {sn}");
        }
    }
}