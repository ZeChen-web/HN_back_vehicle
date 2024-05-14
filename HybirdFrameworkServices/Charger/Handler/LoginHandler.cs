using DotNetty.Transport.Channels;
using HybirdFrameworkCore.Autofac.Attribute;
using HybirdFrameworkDriver.Session;
using HybirdFrameworkServices.Charger.Msg.Charger.Req;
using HybirdFrameworkServices.Charger.Msg.Host.Resp;
using log4net;

namespace HybirdFrameworkServices.Charger.Handler
{
    /// <summary>
    /// 3.3.3 充放电机登陆签到
    /// 监控平台应答充电设备登录签到报文
    /// <code>
    /// 1，保存日志到log
    /// 2，回复签到应答
    /// 3，保存签到应答日志
    /// </code>
    /// </summary>
    [Order(8)]
    [Scope("InstancePerDependency")]
    public class LoginHandler : SimpleChannelInboundHandler<Login>,IBaseHandler
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(LoginHandler));

        protected override void ChannelRead0(IChannelHandlerContext ctx, Login msg)
        {
            msg.ConnProtocolVersion = msg.ConnProtocolVersion0 + "." + msg.ConnProtocolVersion1 + "." +
                                      msg.ConnProtocolVersion2;
            msg.ControllerHardwareVersion = msg.ControllerHardwareVersion0 + "." + msg.ControllerHardwareVersion1 +
                                            "." + msg.ControllerHardwareVersion2;
            msg.ControllerSoftwareVersion = msg.ControllerSoftwareVersion0 + "." + msg.ControllerSoftwareVersion1 +
                                            "." + msg.ControllerSoftwareVersion2;
            int sn = (int)SessionMgr.GetAttrByKey(ctx.Channel.Id.ToString(), "charger_sn");
            Log.Info($"receive {msg} from {sn}");


            LogSignMessage logSignMessage = new LogSignMessage(0);
            logSignMessage.DestAddr = new byte[] { 0x01, 0x02, 0x03 };
            ctx.Channel.WriteAndFlushAsync(logSignMessage);
        }
    }
}