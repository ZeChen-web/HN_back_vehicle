using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module.Socket.Tool
{
    public class ViewLogEventArgs : EventArgs
    {
        public bool ConnectedStatus { get; set; }
        public string IsContent { get; set; }
    }

    public class TcpDataReceivedEventArgs : EventArgs
    {
        public byte[] Data { get; set; }
    }

    public class TcpDataSendEventArgs : EventArgs
    {
        public byte[] Data { get; set; }
    }


    public class FireAlarmEventArgs : EventArgs
    {
        public int BmsNo { get; set; }
    }

}
