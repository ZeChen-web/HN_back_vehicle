using System.Text;
using DotNetty.Buffers;

namespace HybirdFrameworkServices.ChargerManage.Msg;

/**
 * 基础信息实体
 */
public class BaseMsg
{
    public static int StartBodyIndex = 8;

    //请求头
    public Header MHeader = new Header();

    public string ClientIp;


    //请求体
    protected IByteBuffer ByteBuffer { get; set; }

    public BaseMsg()
    {
    }


    public void Parse()
    {
        this.ParseHeader();
        this.ParseBody();
        this.ByteBuffer.Release();
    }

    public BaseMsg(IByteBuffer byteBuffer, string clientIp)
    {
        this.ByteBuffer = byteBuffer;
        this.ClientIp = clientIp;
    }

    protected void ParseHeader()
    {
        MHeader.LengthDomain = this.ByteBuffer.GetUnsignedShortLE(2);

        byte[] bytes = new byte[MHeader.LengthDomain];
        ByteBuffer.ReadBytes(bytes);

        int checksum = 0;
        for (int i = 6; i < bytes.Count() - 1; i++) //这里有校验域所以减一
        {
            checksum += bytes[i];
        }

        // 取校验和的低8位  
        //byte b1 = (byte)(checksum & 0xFF);
        //byte b2 = (byte)(bytes[bytes.Count() - 1] & 0xFF);

        bool checkFlag = (byte)(bytes[bytes.Count() - 1] & 0xFF) == (byte)(checksum & 0xFF);
        if (!checkFlag)
        {
            throw new Exception("报文校验不通过");
        }


        var info = bytes[4];

        //TODO::  修改解密 （目前流转使用的bytebuffer）
        if ((info & (1 << 1)) != 0) //AES加密
        {
            //这里要解密
            List<byte> byteList = bytes.ToList();
            byteList.Remove(8);
            byteList.Remove(8); //移除前面两个长度
            bytes = byteList.ToArray();
        }

        MHeader.InfoDomain = this.ByteBuffer.GetByte(4);
        MHeader.SerialNumberDomain = this.ByteBuffer.GetByte(5);
        MHeader.CMD = this.ByteBuffer.GetUnsignedShortLE(6);
        MHeader.ChecksumDomain = this.ByteBuffer.GetByte(MHeader.LengthDomain - 1);
        //看是否读到chargerNo 否则回塞 ：主要解决一些应答报文不带充电机编号的问题(4位cmd 非业务报文 回塞充电机编号)
        if (MHeader.CMD > 1000)
        {
            Dictionary<string, string> ipNoMap =
                ChargerInfo.ChargerInfoMap.Values.ToDictionary(kvp => kvp.Ip, kvp => kvp.ChargerNo);
            string value;
            ipNoMap.TryGetValue(MHeader.Ip, out value);
            MHeader.ChargerNo = value;
        }
        else
        {
            ByteBuffer.SetReaderIndex(12);
            // 读取接下来的32字节
            byte[] no = new byte[32];
            ByteBuffer.ReadBytes(no);
            MHeader.ChargerNo = Encoding.ASCII.GetString(no);
        }
    }

    public virtual void ParseBody()
    {
    }

    public class Header
    {
        public string Ip { get; set; }

        /// <summary>
        /// 起始域
        /// </summary>
        public ushort OriginDomain1 { get; set; } = 0xAAF5;


        /// <summary>
        /// 长度域 2
        /// </summary>
        public UInt16 LengthDomain { get; set; }

        /// <summary>
        /// 信息域
        /// 
        /// 除了 CMD=1202 加密能用 RSA 加密方式，
        /// 其他报文若是加密，全部是采用 AES方式加密。
        /// <para>bit0-3  当前协议是V2.6值填0x02</para>
        /// </summary>
        public byte InfoDomain { get; set; }

        /// <summary>
        /// 序列号域
        /// </summary>
        public byte SerialNumberDomain { get; set; }

        /// <summary>
        /// 命令代CMD
        /// </summary>
        public UInt16 CMD { get; set; }

        /// <summary>
        /// 数据域
        /// </summary>
        public byte[] DataDomain { get; set; }

        /// <summary>
        /// 校验和域
        /// </summary>
        public byte ChecksumDomain { get; set; }

        public string ChargerNo { get; set; }
    }
}