namespace Rfid;

public static class RfidMgr
{
    private static RfidReadWriteTool RfidReadWriteTool = new RfidReadWriteTool("172.0.30.100");

    /// <summary>
    /// 连接
    /// </summary>
    /// <returns></returns>
    public static bool Connect()
    {
        RfidReadWriteTool.CloseRfid();
        bool bResult = RfidReadWriteTool.ConnectRfid();
        return bResult;
    }

    /// <summary>
    /// 连接
    /// </summary>
    /// <returns></returns>
    public static bool Connected()
    {
        return RfidReadWriteTool.IsConnected;
    }

    /// <summary>
    /// 断开
    /// </summary>
    /// <returns></returns>
    public static bool CloseRfid()
    {
        bool bResult = RfidReadWriteTool.CloseRfid();
        return bResult;
    }

    /// <summary>
    /// 开始读
    /// </summary>
    /// <returns></returns>
    public static bool BeginRead()
    {
        bool bResult = RfidReadWriteTool.ScanRfidUserDataTag();
        return bResult;
    }

    /// <summary>
    /// 停止读
    /// </summary>
    /// <returns></returns>
    public static bool StopRead()
    {
        bool bResult = RfidReadWriteTool.StopRfidResult();
        return bResult;
    }

    /// <summary>
    /// 读取信息
    /// </summary>
    /// <returns></returns>
    public static RfidReadModel? ReadRifd()
    {
        return RfidReadWriteTool.RfidReadModel;
    }
}
