
using System;

namespace Rfid;


public class ViewEventArgs : EventArgs
{
    /// <summary>
    /// 连接状态
    /// </summary>
    public bool IsConnected { get; set; }
    /// <summary>
    /// 连接结果消息
    /// </summary>
    public string MsgContent { get; set; }
}

public class ViewMsgEventArgs : EventArgs
{
    /// <summary>
    /// 发送或接收消息
    /// </summary>
    public string MsgContent { get; set; }
}
