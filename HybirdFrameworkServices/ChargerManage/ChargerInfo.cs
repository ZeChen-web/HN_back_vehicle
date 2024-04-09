namespace HybirdFrameworkServices.ChargerManage;

/**
 * 充电机对象实体类
 */
public class ChargerInfo
{
    
    public static Dictionary<string, ChargerInfo> ChargerInfoMap = new Dictionary<string, ChargerInfo>();
    //充电机编号
    public string? ChargerNo { get; set; }


    //通道id
    public string? ChannelId { get; set; }

    //ip
    public string? Ip { get; set; }


    //端口
    public int Port { get; set; }

    public bool Status { get; set; }


    //构造方法
    public ChargerInfo(string chargerNo, string channelId, string ip, int port)
    {
        this.ChannelId = channelId;

        this.Ip = ip;

        this.Port = port;

        this.ChargerNo = chargerNo;
    }
}