using DotNetty.Transport.Channels;
using HybirdFrameworkServices.ChargerManage.Msg;

namespace HybirdFrameworkServices.ChargerManage.Handler;

public class CMD206Handler:SimpleChannelInboundHandler<CMD206>
{
    protected override void ChannelRead0(IChannelHandlerContext ctx, CMD206 msg)
    {
        //处理
        string chargeNo = msg.MHeader.ChargerNo;
        ChargerInfo chargerInfo;
        ChargerInfo.ChargerInfoMap.TryGetValue(chargeNo, out chargerInfo);

        if (null == chargerInfo)
        {
            throw new Exception("充电机未注册");
        }
        //TODO:: 业务(数据库交互)
        
        
        
        //TODO:: 返回
        ctx.WriteAndFlushAsync(msg);

    }
}