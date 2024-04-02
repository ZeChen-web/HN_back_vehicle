using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HybirdFrameworkEntity
{
    public class Encode
    {
        #region 服务器向充电桩设置/查询工作参数和命令
        /// <summary>
        /// (CMD=1)后台服务器下发充电桩整形工作参数
        /// </summary>
        /// <param name="tcp_client"></param>
        /// <param name="type"></param>
        /// <param name="startAddress"></param>
        /// <param name="num"></param>
        /// <param name="setData"></param>
        public byte[] Send1(byte type, uint startAddress, byte num, byte[] setData)
        {
            APDUModel APDUModel;

            CMD1 CMD1 = new CMD1();
            CMD1.Type = type;
            CMD1.SetAddress = startAddress;
            CMD1.SelectNum = num;
            CMD1.SetByteNum = (ushort)(num * 4);
            CMD1.SetData = setData;

            byte[] bytes = new ChargerSendCMD().SendRCMD1(out APDUModel, CMD1);

            if (APDUModel != null)
            {
                string result = "1后台服务器下发充电桩整形工作参数-发送字节内容：" + ByteUtils.BytesToHexStr(bytes) + "；";
                //Log.LogInstance.WriteLog(result, LogType.Information, "SendLog");
            }
                return bytes;
        }

        /// <summary>
        /// (CMD=3)
        /// </summary>
        /// <param name="tcp_client"></param>
        /// <param name="dest_addr"></param>
        /// <param name="respResult"></param>
        public byte[] Send3(byte type, uint startAddress, byte[] setData)
        {
            APDUModel APDUModel;


            CMD3 CMD3 = new CMD3();
            CMD3.Reserved1 = 0;
            CMD3.Reserved2 = 0;
            CMD3.Type = type;
            CMD3.SAddress = startAddress;
            CMD3.SBytes = cmd3StartAddress[startAddress];
            CMD3.SData = setData;

            byte[] bytes = new ChargerSendCMD().SendRCMD3(out APDUModel, CMD3);

            if (APDUModel != null)
            {
                string result = "3后台服务器下发充电桩字符型参数-发送字节内容：" + ByteUtils.BytesToHexStr(bytes) + "；";
                //Log.LogInstance.WriteLog(result, LogType.Information, "SendLog");
            }
                return bytes;
        }


        /// <summary>
        /// 后台服务器下发充电桩控制命令
        /// </summary>
        /// <param name="tcp_client"></param>
        /// <param name="chargeMuzzle">充电枪口</param>
        /// <param name="startAddress">启始命令地址</param>
        /// <param name="num">命令个数</param>
        /// <param name="setData">命令参数</param>
        public byte[] Send5(byte chargeMuzzle, uint startAddress, byte num, byte[] setData)
        {

            APDUModel APDUModel;

            CMD5 CMD = new CMD5();
            CMD.RechargeableMuzzle = chargeMuzzle;
            CMD.CommandAddress = startAddress;
            CMD.CommandNum = num;
            CMD.CommandLength = (ushort)(num * 4);
            CMD.CommandData = setData;


            byte[] bytes = new ChargerSendCMD().SendRCMD5(out APDUModel, CMD);

            if (APDUModel != null)
            {
                string result = "5后台服务器下发充电桩控制命令-发送字节内容：" + ByteUtils.BytesToHexStr(bytes) + "；";

                //Log.LogInstance.WriteLog(result, LogType.Information, "SendLog");
            }
                return bytes;
        }



        /// <summary>
        /// 后台服务器下发充电桩开启充电控制命令
        /// </summary>
        /// <param name="tcp_client"></param>
        /// <param name="CMD"></param>
        public byte[] Send7(CMD7 CMD)
        {
            APDUModel APDUModel;

            byte[] bytes = new ChargerSendCMD().SendRCMD7(out APDUModel, CMD);
            if (APDUModel != null)
            {

                string result = "7后台服务器下发充电桩开启充电控制命令-发送字节内容：" + ByteUtils.BytesToHexStr(bytes) + "；";

                //Log.LogInstance.WriteLog(result, LogType.Information, "SendLog");
            }
                return bytes;
        }




        public byte[] Send9(byte chargeMuzzle, uint executeResult, uint address, byte[] setData)
        {
            APDUModel APDUModel;

            CMD9 CMD = new CMD9();

            CMD.ChargGunNum = chargeMuzzle;
            CMD.FWResult = executeResult;
            CMD.CommandAddress = address;
            CMD.DataLength = 4;
            CMD.Datas = new byte[4];

            byte[] bytes = new ChargerSendCMD().SendRCMD9(out APDUModel, CMD);

            if (APDUModel != null)
            {
                string result = "9后台服务器应答桩上传命令请求(预留)-发送字节内容：" + ByteUtils.BytesToHexStr(bytes) + "；";

                //Log.LogInstance.WriteLog(result, LogType.Information, "SendLog");
            }
                return bytes;
        }


        #endregion

        #region 充电桩主动上传数据
        /// <summary>
        /// 服务器应答心跳包信息
        /// </summary>
        /// <param name="tcp_client"></param>
        /// <param name="heartbeatNum">心跳应答</param>
        public byte[] Send101(ushort heartbeatNum)
        {
            APDUModel APDUModel;

            CMD101 CMD = new CMD101();

            CMD.HearResponse = heartbeatNum;

            byte[] bytes = new ChargerSendCMD().SendRCMD101(out APDUModel, CMD);
            if (APDUModel != null)
            {

                string result = "101服务器应答心跳包信息-发送字节内容：" + ByteUtils.BytesToHexStr(bytes) + "；";

                //Log.LogInstance.WriteLog(result, LogType.Information, "SendLog");
            }
                return bytes;
        }

        /// <summary>
        /// 服务器应答充电桩状态信息包
        /// </summary>
        /// <param name="tcp_client"></param>
        /// <param name="chargeNum">充电口号</param>
        /// <param name="reportMessage">是否立即上报一次104报文   0-否 、1-是</param>
        public byte[] Send103(byte chargeNum, bool reportMessage)
        {
            APDUModel APDUModel;


            CMD103 CMD = new CMD103();
            CMD.ChargNum = chargeNum;
            CMD.Reported = reportMessage;


            byte[] bytes = new ChargerSendCMD().SendRCMD103(out APDUModel, CMD);
            if (APDUModel != null)
            {
                string result = "103服务器应答充电桩状态信息包-发送字节内容：" + ByteUtils.BytesToHexStr(bytes) + "；";

                //Log.LogInstance.WriteLog(result, LogType.Information, "SendLog");
            }
                return bytes;
        }

        /// <summary>
        /// 服务器应答充电桩签到命令
        /// </summary>
        /// <param name="tcp_client"></param>
        /// <param name="cMD"></param>
        public byte[] Send105(CMD105 CMD)
        {
            APDUModel APDUModel;

            byte[] bytes = new ChargerSendCMD().SendRCMD105(out APDUModel, CMD);
            if (APDUModel != null)
            {
                string result = "105服务器应答充电桩签到命令-发送字节内容：" + ByteUtils.BytesToHexStr(bytes) + "；";

                //Log.LogInstance.WriteLog(result, LogType.Information, "SendLog");
            }
                return bytes;
        }

        /// <summary>
        /// 服务器应答充电桩告警信息
        /// </summary>
        /// <param name="tcp_client"></param>
        public byte[] Send107()
        {
            APDUModel APDUModel;

            CMD107 CMD = new CMD107();

            byte[] bytes = new ChargerSendCMD().SendRCMD107(out APDUModel, CMD);
            if (APDUModel != null)
            {
                string result = "107服务器应答充电桩告警信息-发送字节内容：" + ByteUtils.BytesToHexStr(bytes) + "；";

                //Log.LogInstance.WriteLog(result, LogType.Information, "SendLog");
            }
                return bytes;
        }

        /// <summary>
        /// 服务器应答充电桩告警信息
        /// </summary>
        /// <param name="tcp_client"></param>
        public byte[] Send109()
        {
            APDUModel APDUModel;



            CMD109 CMD = new CMD109();


            byte[] bytes = new ChargerSendCMD().SendRCMD109(out APDUModel, CMD);
            if (APDUModel != null)
            {
                string result = "109服务器应答充电桩启动完成命令-发送字节内容：" + ByteUtils.BytesToHexStr(bytes) + "；";

                //Log.LogInstance.WriteLog(result, LogType.Information, "SendLog");
            }
                return bytes;
        }

        public byte[] Send111(byte messageType)
        {
            APDUModel APDUModel;


            CMD111 CMD = new CMD111();

            CMD.MessageType = messageType;


            byte[] bytes = new ChargerSendCMD().SendRCMD111(out APDUModel, CMD);
            if (APDUModel != null)
            {
                string result = "111服务器应答充电桩上报模块信息（预留）-发送字节内容：" + ByteUtils.BytesToHexStr(bytes) + "；";

                //Log.LogInstance.WriteLog(result, LogType.Information, "SendLog");
            }
                return bytes;
        }

        /// <summary>
        /// 服务器查询最近一次充电各时段信息
        /// </summary>
        /// <param name="tcp_client"></param>
        /// <param name="chargeNum">充电口号</param>
        /// <param name="sign">标志</param>
        public byte[] Send113(byte chargeNum, byte sign)
        {
            APDUModel APDUModel;

            CMD113 CMD = new CMD113();

            CMD.ChargNum = chargeNum;
            CMD.Sign = sign;


            byte[] bytes = new ChargerSendCMD().SendRCMD113(out APDUModel, CMD);
            if (APDUModel != null)
            {
                string result = "113服务器查询最近一次充电各时段信息-发送字节内容：" + ByteUtils.BytesToHexStr(bytes) + "；";

                //Log.LogInstance.WriteLog(result, LogType.Information, "SendLog");
            }
                return bytes;
        }

        #endregion

        #region 充电信息数据

        /// <summary>
        /// (CMD=5)
        /// </summary>
        /// <param name="tcp_client"></param>
        /// <param name="dest_addr"></param>
        /// <param name="respResult"></param>
        public byte[] Send201(CMD201 CMD, uint func)
        {

            byte[] bytes = new ChargerSendCMD().SendRCMD201(out APDUModel APDUModel, CMD, func);
            string result = "201服务器应答充电桩上报充电信息报文-发送字节内容：" + ByteUtils.BytesToHexStr(bytes) + "；";

            //Log.LogInstance.WriteLog(result, LogType.Information, "SendLog");
            return bytes;
        }



        public byte[] Send203(CMD203 CMD)
        {
            byte[] bytes = new ChargerSendCMD().SendRCMD203(out APDUModel APDUModel, CMD);
            string result = "203服务器应答账户查询信息-发送字节内容：" + ByteUtils.BytesToHexStr(bytes) + "；";

            //Log.LogInstance.WriteLog(result, LogType.Information, "SendLog");
            return bytes;
        }



        public byte[] Send205(uint value03, uint value04)
        {
            CMD205 CMD = new CMD205();
            CMD.Reserved1 = 0;
            CMD.Reserved2 = 0;
            CMD.ResponseCode = value03;
            if (CMD.ResponseCode == 0)
            {
                CMD.Balance = value04;
            }
            else
            {
                CMD.Balance = 0;
            }

            byte[] bytes = new ChargerSendCMD().SendRCMD205(out APDUModel APDUModel, CMD);
            string result = "205服务器应答充电密码验证报文（预留）-发送字节内容：" + ByteUtils.BytesToHexStr(bytes) + "；";

            //Log.LogInstance.WriteLog(result, LogType.Information, "SendLog");
            return bytes;
        }



        public byte[] Send207(CMD208 CMD208, string value06, string value07, byte value08, byte value09, uint value10, ulong value11)
        {
            CMD207 CMD = new CMD207();
            CMD.Reserved1 = 0;
            CMD.Reserved2 = 0;
            CMD.ASCIINum = CMD208.ASCIINum;
            CMD.ChargGunNum = CMD208.ChargGunNum;
            CMD.VINNum = CMD208.VINNum;
            CMD.VINBindAccount = value06;
            CMD.ChargSerialNum = value07;
            CMD.VerifyResult = value08;
            CMD.VerifyCause = value09;
            CMD.RechBalance = value10;
            CMD.StopCode = value11;
            byte[] bytes = new ChargerSendCMD().SendRCMD207(out APDUModel APDUModel, CMD);
            string result = "207平台回复“即插即充”请求充电结果-发送字节内容：" + ByteUtils.BytesToHexStr(bytes) + "；";

            //Log.LogInstance.WriteLog(result, LogType.Information, "SendLog");
            return bytes;
        }



        public byte[] Send209(CMD210 CMD210, string value05)
        {
            CMD209 CMD = new CMD209();
            CMD.Reserved1 = CMD210.Reserved1;
            CMD.Reserved2 = CMD210.Reserved2;
            CMD.ASCIINum = CMD210.ASCIINum;
            CMD.ChargGunNum = CMD210.ChargGunNum;
            CMD.VINNum = value05;
            byte[] bytes = new ChargerSendCMD().SendRCMD209(out APDUModel APDUModel, CMD);
            string result = "209平台回复“即插即充”启动充电结果-发送字节内容：" + ByteUtils.BytesToHexStr(bytes) + "；";

            //Log.LogInstance.WriteLog(result, LogType.Information, "SendLog");
            return bytes;
        }

        public byte[] Send221(CMD221 CMD221, uint value05)
        {
            CMD221 CMD = new CMD221();
            CMD.Reserved1 = CMD221.Reserved1;
            CMD.Reserved2 = CMD221.Reserved2;
            CMD.ChargNum = CMD221.ChargNum;
            CMD.ChargID = CMD221.ChargID;
            CMD.IndexNum = value05;
            byte[] bytes = new ChargerSendCMD().SendRCMD221(out APDUModel APDUModel, CMD);
            string result = "站控响应充放电机上报模块状态-发送字节内容：" + ByteUtils.BytesToHexStr(bytes) + "；";

            //Log.LogInstance.WriteLog(result, LogType.Information, "SendLog");
            return bytes;
        }


        #endregion

        #region 直流充电桩 BMS 信息数据(预留) 

        public byte[] Send301()
        {
            CMD301 CMD = new CMD301();
            CMD.Reserved1 = 0;
            CMD.Reserved2 = 0;
            byte[] bytes = new ChargerSendCMD().SendRCMD301(out APDUModel APDUModel, CMD);
            string result = "301服务器应答充电桩上报BMS信息-发送字节内容：" + ByteUtils.BytesToHexStr(bytes) + "；";

            //Log.LogInstance.WriteLog(result, LogType.Information, "SendLog");
            return bytes;
        }


        public byte[] Send303()
        {
            CMD303 CMD = new CMD303();
            CMD.Reserved1 = 0;
            CMD.Reserved2 = 0;
            byte[] bytes = new ChargerSendCMD().SendRCMD303(out APDUModel APDUModel, CMD);
            string result = "303服务器应答充电桩上报BMS信息-发送字节内容：" + ByteUtils.BytesToHexStr(bytes) + "；";

            //Log.LogInstance.WriteLog(result, LogType.Information, "SendLog");
            return bytes;
        }
        #endregion

        #region 历史记录

        public byte[] Send401(string chargingSerialNum, uint startIndex)
        {
            CMD401 CMD = new CMD401();
            CMD.Reserved1 = 0;
            CMD.Reserved2 = 0;
            CMD.SelectIndex = startIndex;
            CMD.ChargSerialNum = chargingSerialNum;
            byte[] bytes = new ChargerSendCMD().SendRCMD401(out APDUModel APDUModel, CMD);
            string result = "401/421服务器查询充电桩历史充电记录-发送字节内容：" + ByteUtils.BytesToHexStr(bytes) + "；";

            //Log.LogInstance.WriteLog(result, LogType.Information, "SendLog");
            return bytes;
        }
        #endregion

        #region 升级命令

        public byte[] Send1001(uint instruct)
        {
            CMD1001 CMD = new CMD1001();
            CMD.CInstruction = instruct;
            byte[] bytes = new ChargerSendCMD().SendRCMD1001(out APDUModel APDUModel, CMD);
            string result = "1001服务器下发擦除指令-发送字节内容：" + ByteUtils.BytesToHexStr(bytes) + "；";

            //Log.LogInstance.WriteLog(result, LogType.Information, "SendLog");
            return bytes;
        }

        public byte[] Send1003(string fileName)
        {
            CMD1003 CMD = new CMD1003();
            CMD.Filename = fileName;
            byte[] bytes = new ChargerSendCMD().SendRCMD1003(out APDUModel APDUModel, CMD);
            string result = "1003服务器下发升级文件名指令-发送字节内容：" + ByteUtils.BytesToHexStr(bytes) + "；";

            //Log.LogInstance.WriteLog(result, LogType.Information, "SendLog");
            return bytes;
        }

        public byte[] Send1005(uint fileLength)
        {
            CMD1005 CMD = new CMD1005();
            CMD.FileLength = fileLength;
            byte[] bytes = new ChargerSendCMD().SendRCMD1005(out APDUModel APDUModel, CMD);
            string result = "1005服务器下发升级文件大小-发送字节内容：" + ByteUtils.BytesToHexStr(bytes) + "；";

            //Log.LogInstance.WriteLog(result, LogType.Information, "SendLog");
            return bytes;
        }

        public byte[] Send1007(string updata)
        {
            CMD1007 CMD = new CMD1007();
            CMD.UpFileData = updata;
            byte[] bytes = new ChargerSendCMD().SendRCMD1007(out APDUModel APDUModel, CMD);
            string result = "1007服务器下发升级文件数据-发送字节内容：" + ByteUtils.BytesToHexStr(bytes) + "；";

            //Log.LogInstance.WriteLog(result, LogType.Information, "SendLog");
            return bytes;
        }

        public byte[] Send1009(uint Reserved1)
        {
            CMD1009 CMD = new CMD1009();
            CMD.Reserved1 = Reserved1;
            byte[] bytes = new ChargerSendCMD().SendRCMD1009(out APDUModel APDUModel, CMD);
            string result = "1009服务器下发升级文件数据结束指令-发送字节内容：" + ByteUtils.BytesToHexStr(bytes) + "；";

            //Log.LogInstance.WriteLog(result, LogType.Information, "SendLog");
            return bytes;
        }

        public byte[] Send1011(uint Reserved1)
        {
            CMD1011 CMD = new CMD1011();
            CMD.Reserved1 = 0;
            byte[] bytes = new ChargerSendCMD().SendRCMD1011(out APDUModel APDUModel, CMD);
            string result = "1011服务器下发重启指令-发送字节内容：" + ByteUtils.BytesToHexStr(bytes) + "；";

            //Log.LogInstance.WriteLog(result, LogType.Information, "SendLog");
            return bytes;
        }

        public byte[] Send1021(uint results, string description)
        {
            CMD1021 CMD = new CMD1021();
            CMD.ResponseResult = results;
            CMD.ResponsExplain = description;
            byte[] bytes = new ChargerSendCMD().SendRCMD1021(out APDUModel APDUModel, CMD);
            string result = "1021服务器回复充电桩主动请求升级命令-发送字节内容：" + ByteUtils.BytesToHexStr(bytes) + "；";

            //Log.LogInstance.WriteLog(result, LogType.Information, "SendLog");
            return bytes;
        }
        #endregion

        #region 与计费策略相关的指令


        public byte[] Send1101()
        {
            byte[] bytes = new ChargerSendCMD().SendRCMD1101(out APDUModel APDUModel);
            string result = "1101后台服务器查询24时电费计价策略信息-发送字节内容：" + ByteUtils.BytesToHexStr(bytes) + "；";

            //Log.LogInstance.WriteLog(result, LogType.Information, "SendLog");
            return bytes;
        }

        public byte[] Send1103(CMD1103 CMD)
        {
            byte[] bytes = new ChargerSendCMD().SendRCMD1103(out APDUModel APDUModel, CMD);
            string result = "1103后台服务器设置24时段电费计价策略信息-发送字节内容：" + ByteUtils.BytesToHexStr(bytes) + "；";

            //Log.LogInstance.WriteLog(result, LogType.Information, "SendLog");
            return bytes;
        }

        public byte[] Send1105(CMD1105 CMD)
        {
            byte[] bytes = new ChargerSendCMD().SendRCMD1105(out APDUModel APDUModel, CMD);
            string result = "1105后台服务器设置分时段计价策略信息-发送字节内容：" + ByteUtils.BytesToHexStr(bytes) + "；";

            //Log.LogInstance.WriteLog(result, LogType.Information, "SendLog");
            return bytes;
        }

        public byte[] Send1107()
        {
            byte[] bytes = new ChargerSendCMD().SendRCMD1107(out APDUModel APDUModel);
            string result = "1107后台服务器查询分时电费计价策略信息-发送字节内容：" + ByteUtils.BytesToHexStr(bytes) + "；";

            //Log.LogInstance.WriteLog(result, LogType.Information, "SendLog");
            return bytes;
        }
        #endregion

        #region 白名单报文


        public byte[] Send1301(CMD1301 CMD)
        {
            byte[] bytes = new ChargerSendCMD().SendRCMD1301(out APDUModel APDUModel, CMD);
            string result = "1301服务器下发白名单操作日志数据包-发送字节内容：" + ByteUtils.BytesToHexStr(bytes) + "；";

            //Log.LogInstance.WriteLog(result, LogType.Information, "SendLog");
            return bytes;
        }

        #endregion

        #region FTP 远程升级和 FTP 方式日志上传

        public byte[] Send1401(CMD1401 CMD)
        {
            byte[] bytes = new ChargerSendCMD().SendRCMD1401(out APDUModel APDUModel, CMD);
            string result = "1401服务器下发FTP远程升级命令-发送字节内容：" + ByteUtils.BytesToHexStr(bytes) + "；";

            //Log.LogInstance.WriteLog(result, LogType.Information, "SendLog");
            return bytes;
        }

        public byte[] Send1406(CMD1406 CMD)
        {
            byte[] bytes = new ChargerSendCMD().SendRCMD1406(out APDUModel APDUModel, CMD);
            string result = "1406服务器下发获取充电桩日志信息命令-发送字节内容：" + ByteUtils.BytesToHexStr(bytes) + "；";

            //Log.LogInstance.WriteLog(result, LogType.Information, "SendLog");
            return bytes;
        }
        #endregion

        #region 协议方式日志上传

        public byte[] Send1502(uint responseCode)
        {
            CMD1502 CMD = new CMD1502();

            CMD.AnswerCode = responseCode;
            byte[] bytes = new ChargerSendCMD().SendRCMD1502(out APDUModel APDUModel, CMD);
            string result = "cmd1502 服务器允许上传-发送字节内容：" + ByteUtils.BytesToHexStr(bytes) + "；";

            //Log.LogInstance.WriteLog(result, LogType.Information, "SendLog");
            return bytes;
        }

        public byte[] Send1504(uint logo, uint successReservedMessageNum)
        {
            CMD1504 CMD = new CMD1504();
            CMD.Reserved1 = 0;
            CMD.Reserved2 = 0;
            CMD.Sign = logo;
            CMD.ReceiveMessageNum = successReservedMessageNum;
            byte[] bytes = new ChargerSendCMD().SendRCMD1504(out APDUModel APDUModel, CMD);
            string result = "1504服务器应答上传日志-发送字节内容：" + ByteUtils.BytesToHexStr(bytes) + "；";

            //Log.LogInstance.WriteLog(result, LogType.Information, "SendLog");
            return bytes;
        }

        public byte[] Send1506()
        {
            CMD1506 CMD = new CMD1506();
            CMD.Reserved1 = 0;
            CMD.Reserved1 = 0;
            byte[] bytes = new ChargerSendCMD().SendRCMD1506(out APDUModel APDUModel, CMD);
            string result = "1506当前文件接收完成-发送字节内容：" + ByteUtils.BytesToHexStr(bytes) + "；";

            //Log.LogInstance.WriteLog(result, LogType.Information, "SendLog");
            return bytes;
        }
        #endregion

        /// <summary>
        /// 
        /// </summary>
        Dictionary<uint, ushort> cmd3StartAddress = new Dictionary<uint, ushort>()
        {
            {1, 32},
            {2, 8},
            {3, 8},
            {4, 8},
            {5, 6},
            {6, 16},
            {7, 256},
            {8, 16},
            {9, 16},
            {10, 256},
            {11, 128},
            {12, 12},
            {13, 64},
            {14, 8},
            {15, 256},
            {16, 256},
            {17, 256},
            {18, 256},
            {19, 256},
            { 20, 256},
        };

    }

    public class ChargerSendCMD
    {
        #region 协议格式
        public byte[] SendRCMD1(out APDUModel APDUModel, CMD1 CMD)
        {

            byte[] result = null;

            APDUModel model = new APDUModel();
            model.OriginDomain1 = 0xAA;
            model.OriginDomain2 = 0xF5;
            model.infoDomain = 0x02;
            model.SerialNumberDomain = 0xff;
            model.CMD = 1;
            model.checksumDomain = 0x01;


            model.dataDomain = GetRCMD1DataInfo(CMD);          //数据域
            model.LengthDomain = Convert.ToUInt16(9 + model.dataDomain.Length);  //报文长度

            List<byte> lstResult = new List<byte>();
            lstResult.AddRange(APCI(model).ToArray());
            result = lstResult.ToArray();

            APDUModel = model;
            return result;
        }

        /// <summary>
        /// 获取鉴权消息体字节数组
        /// </summary>
        /// <param name="auth"></param>
        /// <returns>鉴权消息体字节数组</returns>
        private byte[] GetRCMD1DataInfo(CMD1 CMD1)
        {
            byte[] results = null;
            if (CMD1 != null)
            {
                List<byte> lstContent = new List<byte>();

                lstContent.AddRange(BitConverter.GetBytes(CMD1.WorkingData_Reserved1));
                lstContent.AddRange(BitConverter.GetBytes(CMD1.WorkingData_Reserved2));
                lstContent.Add(CMD1.Type);
                lstContent.AddRange(BitConverter.GetBytes(CMD1.SetAddress));//起始地址
                lstContent.Add(CMD1.SelectNum);//查询个数
                lstContent.AddRange(BitConverter.GetBytes(CMD1.SetByteNum));//参数字节数
                if (CMD1.Type == 1)
                {
                    lstContent.AddRange(CMD1.SetData);
                }

                results = lstContent.ToArray();
            }
            return results;
        }

        public byte[] SendRCMD3(out APDUModel APDUModel, CMD3 CMD3)
        {
            byte[] result = null;

            APDUModel model = new APDUModel();
            model.OriginDomain1 = 0xAA;
            model.OriginDomain2 = 0xF5;
            model.infoDomain = 0x02;
            model.SerialNumberDomain = 0xff;
            model.CMD = 3;
            model.checksumDomain = 0x01;


            model.dataDomain = GetRCMD3DataInfo(CMD3);          //数据域
            model.LengthDomain = Convert.ToUInt16(9 + model.dataDomain.Length);  //报文长度

            List<byte> lstResult = new List<byte>();
            lstResult.AddRange(APCI(model).ToArray());
            result = lstResult.ToArray();

            APDUModel = model;
            return result;
        }

        /// <summary>
        /// 获取鉴权消息体字节数组
        /// </summary>
        /// <param name="auth"></param>
        /// <returns>鉴权消息体字节数组</returns>
        private byte[] GetRCMD3DataInfo(CMD3 CMD)
        {
            byte[] results = null;
            if (CMD != null)
            {
                List<byte> lstContent = new List<byte>();

                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved1));
                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved2));
                lstContent.Add(CMD.Type);
                lstContent.AddRange(BitConverter.GetBytes(CMD.SAddress));
                lstContent.AddRange(BitConverter.GetBytes(CMD.SBytes));
                if (CMD.Type == 1)
                {
                    lstContent.AddRange(CMD.SData);
                }
                results = lstContent.ToArray();
            }
            return results;
        }
        public byte[] SendRCMD5(out APDUModel APDUModel, CMD5 cMD5)
        {
            byte[] result = null;

            APDUModel model = new APDUModel();
            model.OriginDomain1 = 0xAA;
            model.OriginDomain2 = 0xF5;
            model.infoDomain = 0x02;
            model.SerialNumberDomain = 0xff;
            model.CMD = 5;
            model.checksumDomain = 0x01;

            model.dataDomain = GetRCMD5DataInfo(cMD5);          //数据域
            model.LengthDomain = Convert.ToUInt16(9 + model.dataDomain.Length);  //报文长度

            List<byte> lstResult = new List<byte>();
            lstResult.AddRange(APCI(model).ToArray());
            result = lstResult.ToArray();

            APDUModel = model;
            return result;
        }

        /// <summary>
        /// 获取鉴权消息体字节数组
        /// </summary>
        /// <param name="auth"></param>
        /// <returns>鉴权消息体字节数组</returns>
        private byte[] GetRCMD5DataInfo(CMD5 CMD)
        {
            byte[] results = null;
            if (CMD != null)
            {
                List<byte> lstContent = new List<byte>();

                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved1));
                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved2));
                lstContent.Add(CMD.RechargeableMuzzle);
                lstContent.AddRange(BitConverter.GetBytes(CMD.CommandAddress));
                lstContent.Add(CMD.CommandNum);
                lstContent.AddRange(BitConverter.GetBytes(CMD.CommandLength));
                lstContent.AddRange(CMD.CommandData);
                results = lstContent.ToArray();
            }
            return results;
        }


        public byte[] SendRCMD7(out APDUModel APDUModel, CMD7 CMD)
        {
            byte[] result = null;

            APDUModel model = new APDUModel();
            model.OriginDomain1 = 0xAA;
            model.OriginDomain2 = 0xF5;
            model.infoDomain = 0x02;
            model.SerialNumberDomain = 0xff;
            model.CMD = 7;
            model.checksumDomain = 0x01;



            model.dataDomain = GetRCMD7DataInfo(CMD);          //数据域
            model.LengthDomain = Convert.ToUInt16(9 + model.dataDomain.Length);  //报文长度

            List<byte> lstResult = new List<byte>();
            lstResult.AddRange(APCI(model).ToArray());
            result = lstResult.ToArray();

            APDUModel = model;
            return result;
        }

        /// <summary>
        /// 获取鉴权消息体字节数组
        /// </summary>
        /// <param name="auth"></param>
        /// <returns>鉴权消息体字节数组</returns>
        private byte[] GetRCMD7DataInfo(CMD7 CMD)
        {
            byte[] results = null;
            if (CMD != null)
            {
                List<byte> lstContent = new List<byte>();

                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved1));
                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved));
                lstContent.Add(CMD.ChargMuzzle);
                lstContent.AddRange(BitConverter.GetBytes(CMD.ChargeType));
                lstContent.AddRange(BitConverter.GetBytes(CMD.ChargeStopPassword));
                lstContent.AddRange(BitConverter.GetBytes(CMD.ChargStrategy));
                lstContent.AddRange(BitConverter.GetBytes(CMD.ChargStrategyPara));
                lstContent.AddRange(BitConverter.GetBytes(CMD.ScheduleStartupTime));
                lstContent.Add(CMD.OutTime);
                lstContent.AddRange(ByteUtils.ToByteByHexStr32(CMD.CardNumber, 32));
                lstContent.Add(CMD.NetOutageSign);
                lstContent.AddRange(BitConverter.GetBytes(CMD.MaxElectric));
                lstContent.AddRange(ByteUtils.ToByteByHexStr32(CMD.SerialNum, 32));
                lstContent.Add(CMD.BMSVoltage);
                lstContent.AddRange(BitConverter.GetBytes(CMD.Balance));
                lstContent.Add(CMD.DisOrChargeMark);
                results = lstContent.ToArray();
            }
            return results;
        }


        public byte[] SendRCMD9(out APDUModel APDUModel, CMD9 CMD)
        {
            byte[] result = null;

            APDUModel model = new APDUModel();
            model.OriginDomain1 = 0xAA;
            model.OriginDomain2 = 0xF5;
            model.infoDomain = 0x02;
            model.SerialNumberDomain = 0xff;
            model.CMD = 9;
            model.checksumDomain = 0x01;



            model.dataDomain = GetRCMD9DataInfo(CMD);          //数据域
            model.LengthDomain = Convert.ToUInt16(9 + model.dataDomain.Length);  //报文长度

            List<byte> lstResult = new List<byte>();
            lstResult.AddRange(APCI(model).ToArray());
            result = lstResult.ToArray();

            APDUModel = model;
            return result;
        }

        /// <summary>
        /// 获取鉴权消息体字节数组
        /// </summary>
        /// <param name="auth"></param>
        /// <returns>鉴权消息体字节数组</returns>
        private byte[] GetRCMD9DataInfo(CMD9 CMD)
        {
            byte[] results = null;
            if (CMD != null)
            {
                List<byte> lstContent = new List<byte>();

                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved1));
                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved2));
                lstContent.AddRange(BitConverter.GetBytes(CMD.ChargGunNum));
                lstContent.AddRange(BitConverter.GetBytes(CMD.FWResult));
                lstContent.AddRange(BitConverter.GetBytes(CMD.CommandAddress));
                lstContent.AddRange(BitConverter.GetBytes(CMD.DataLength));
                lstContent.AddRange(CMD.Datas);

                results = lstContent.ToArray();
            }
            return results;
        }
        #endregion

        #region 充电桩主动上传数据

        public byte[] SendRCMD101(out APDUModel APDUModel, CMD101 CMD)
        {
            byte[] result = null;

            APDUModel model = new APDUModel();
            model.OriginDomain1 = 0xAA;
            model.OriginDomain2 = 0xF5;
            model.infoDomain = 0x02;
            model.SerialNumberDomain = 0xff;
            model.CMD = 101;
            model.checksumDomain = 0x01;



            model.dataDomain = GetRCMD101DataInfo(CMD);          //数据域
            model.LengthDomain = Convert.ToUInt16(9 + model.dataDomain.Length);  //报文长度

            List<byte> lstResult = new List<byte>();
            lstResult.AddRange(APCI(model).ToArray());
            result = lstResult.ToArray();

            APDUModel = model;
            return result;
        }

        /// <summary>
        /// 获取鉴权消息体字节数组
        /// </summary>
        /// <param name="auth"></param>
        /// <returns>鉴权消息体字节数组</returns>
        private byte[] GetRCMD101DataInfo(CMD101 CMD)
        {
            byte[] results = null;
            if (CMD != null)
            {
                List<byte> lstContent = new List<byte>();

                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved1));
                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved2));
                lstContent.AddRange(BitConverter.GetBytes(CMD.HearResponse));

                results = lstContent.ToArray();
            }
            return results;
        }


        public byte[] SendRCMD103(out APDUModel APDUModel, CMD103 CMD)
        {
            byte[] result = null;

            APDUModel model = new APDUModel();
            model.OriginDomain1 = 0xAA;
            model.OriginDomain2 = 0xF5;
            model.infoDomain = 0x02;
            model.SerialNumberDomain = 0xff;
            model.CMD = 103;
            model.checksumDomain = 0x01;


            model.dataDomain = GetRCMD103DataInfo(CMD);          //数据域
            model.LengthDomain = Convert.ToUInt16(9 + model.dataDomain.Length);  //报文长度

            List<byte> lstResult = new List<byte>();
            lstResult.AddRange(APCI(model).ToArray());
            result = lstResult.ToArray();

            APDUModel = model;
            return result;
        }

        /// <summary>
        /// 获取鉴权消息体字节数组
        /// </summary>
        /// <param name="auth"></param>
        /// <returns>鉴权消息体字节数组</returns>
        private byte[] GetRCMD103DataInfo(CMD103 CMD)
        {
            byte[] results = null;
            if (CMD != null)
            {
                List<byte> lstContent = new List<byte>();

                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved1));
                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved2));
                lstContent.Add(CMD.ChargNum);
                lstContent.Add(Convert.ToByte(CMD.Reported));

                results = lstContent.ToArray();
            }
            return results;
        }

        public byte[] SendRCMD105(out APDUModel APDUModel, CMD105 CMD)
        {
            byte[] result = null;

            APDUModel model = new APDUModel();
            model.OriginDomain1 = 0xAA;
            model.OriginDomain2 = 0xF5;
            model.infoDomain = 0x02;
            model.SerialNumberDomain = 0xff;
            model.CMD = 105;
            model.checksumDomain = 0x01;



            model.dataDomain = GetRCMD105DataInfo(CMD);          //数据域
            model.LengthDomain = Convert.ToUInt16(9 + model.dataDomain.Length);  //报文长度

            List<byte> lstResult = new List<byte>();
            lstResult.AddRange(APCI(model).ToArray());
            result = lstResult.ToArray();

            APDUModel = model;
            return result;
        }

        /// <summary>
        /// 获取鉴权消息体字节数组
        /// </summary>
        /// <param name="auth"></param>
        /// <returns>鉴权消息体字节数组</returns>
        private byte[] GetRCMD105DataInfo(CMD105 CMD105)
        {
            byte[] results = null;
            if (CMD105 != null)
            {
                List<byte> lstContent = new List<byte>();

                lstContent.AddRange(BitConverter.GetBytes(CMD105.Reserved1));
                lstContent.AddRange(BitConverter.GetBytes(CMD105.Reserved2));
                lstContent.AddRange(BitConverter.GetBytes(CMD105.NumResponse));
                lstContent.Add(CMD105.LoginVerify);
                lstContent.Add(CMD105.EncryptionFlag);
                if (CMD105.EncryptionFlag == 1)
                {
                    lstContent.AddRange(ByteUtils.ToByteByHexStr(CMD105.RSAComModule));
                    lstContent.AddRange(BitConverter.GetBytes(CMD105.RSAComSecret));
                }
                lstContent.Add(CMD105.StSign);
                lstContent.AddRange(BitConverter.GetBytes(CMD105.BCDTime));
                lstContent.Add(CMD105.MessageUpload);
                if (CMD105.EncryptionFlag == 1)
                    lstContent.AddRange(ByteUtils.ToByteByHexStr(CMD105.AESSecretKey));
                results = lstContent.ToArray();
            }
            return results;
        }


        public byte[] SendRCMD107(out APDUModel APDUModel, CMD107 CMD)
        {
            byte[] result = null;

            APDUModel model = new APDUModel();
            model.OriginDomain1 = 0xAA;
            model.OriginDomain2 = 0xF5;
            model.infoDomain = 0x02;
            model.SerialNumberDomain = 0xff;
            model.CMD = 107;
            model.checksumDomain = 0x01;



            model.dataDomain = GetRCMD107DataInfo(CMD);          //数据域
            model.LengthDomain = Convert.ToUInt16(9 + model.dataDomain.Length);  //报文长度

            List<byte> lstResult = new List<byte>();
            lstResult.AddRange(APCI(model).ToArray());
            result = lstResult.ToArray();

            APDUModel = model;
            return result;
        }

        /// <summary>
        /// 获取鉴权消息体字节数组
        /// </summary>
        /// <param name="auth"></param>
        /// <returns>鉴权消息体字节数组</returns>
        private byte[] GetRCMD107DataInfo(CMD107 CMD)
        {
            byte[] results = null;
            if (CMD != null)
            {
                List<byte> lstContent = new List<byte>();

                //lstContent.AddRange(BitConverter.GetBytes(CMD.value01));
                //lstContent.AddRange(BitConverter.GetBytes(CMD.value02));
                //lstContent.AddRange(BitConverter.GetBytes(CMD.value03));

                results = lstContent.ToArray();
            }
            return results;
        }


        public byte[] SendRCMD109(out APDUModel APDUModel, CMD109 CMD)
        {
            byte[] result = null;

            APDUModel model = new APDUModel();
            model.OriginDomain1 = 0xAA;
            model.OriginDomain2 = 0xF5;
            model.infoDomain = 0x02;
            model.SerialNumberDomain = 0xff;
            model.CMD = 109;
            model.checksumDomain = 0x01;


            model.dataDomain = GetRCMD109DataInfo(CMD);          //数据域
            model.LengthDomain = Convert.ToUInt16(9 + model.dataDomain.Length);  //报文长度

            List<byte> lstResult = new List<byte>();
            lstResult.AddRange(APCI(model).ToArray());
            result = lstResult.ToArray();

            APDUModel = model;
            return result;
        }

        /// <summary>
        /// 获取鉴权消息体字节数组
        /// </summary>
        /// <param name="auth"></param>
        /// <returns>鉴权消息体字节数组</returns>
        private byte[] GetRCMD109DataInfo(CMD109 CMD)
        {
            byte[] results = null;
            if (CMD != null)
            {
                List<byte> lstContent = new List<byte>();

                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved1));
                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved2));

                results = lstContent.ToArray();
            }
            return results;
        }


        public byte[] SendRCMD111(out APDUModel APDUModel, CMD111 CMD)
        {
            byte[] result = null;

            APDUModel model = new APDUModel();
            model.OriginDomain1 = 0xAA;
            model.OriginDomain2 = 0xF5;
            model.infoDomain = 0x02;
            model.SerialNumberDomain = 0xff;
            model.CMD = 111;
            model.checksumDomain = 0x01;


            model.dataDomain = GetRCMD111DataInfo(CMD);          //数据域
            model.LengthDomain = Convert.ToUInt16(9 + model.dataDomain.Length);  //报文长度

            List<byte> lstResult = new List<byte>();
            lstResult.AddRange(APCI(model).ToArray());
            result = lstResult.ToArray();

            APDUModel = model;
            return result;
        }

        /// <summary>
        /// 获取鉴权消息体字节数组
        /// </summary>
        /// <param name="auth"></param>
        /// <returns>鉴权消息体字节数组</returns>
        private byte[] GetRCMD111DataInfo(CMD111 CMD)
        {
            byte[] results = null;
            if (CMD != null)
            {
                List<byte> lstContent = new List<byte>();

                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved1));
                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved2));
                lstContent.AddRange(BitConverter.GetBytes(CMD.MessageType));

                results = lstContent.ToArray();
            }
            return results;
        }

        public byte[] SendRCMD113(out APDUModel APDUModel, CMD113 CMD)
        {
            byte[] result = null;

            APDUModel model = new APDUModel();
            model.OriginDomain1 = 0xAA;
            model.OriginDomain2 = 0xF5;
            model.infoDomain = 0x02;
            model.SerialNumberDomain = 0xff;
            model.CMD = 113;
            model.checksumDomain = 0x01;

            model.dataDomain = GetRCMD113DataInfo(CMD);          //数据域
            model.LengthDomain = Convert.ToUInt16(9 + model.dataDomain.Length);  //报文长度

            List<byte> lstResult = new List<byte>();
            lstResult.AddRange(APCI(model).ToArray());
            result = lstResult.ToArray();

            APDUModel = model;
            return result;
        }

        /// <summary>
        /// 获取鉴权消息体字节数组
        /// </summary>
        /// <param name="auth"></param>
        /// <returns>鉴权消息体字节数组</returns>
        private byte[] GetRCMD113DataInfo(CMD113 CMD)
        {
            byte[] results = null;
            if (CMD != null)
            {
                List<byte> lstContent = new List<byte>();

                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved1));
                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved2));
                lstContent.Add(CMD.ChargNum);
                lstContent.Add(Convert.ToByte(CMD.Sign));

                results = lstContent.ToArray();
            }
            return results;
        }
        #endregion

        #region 充电信息数据

        public byte[] SendRCMD201(out APDUModel APDUModel, CMD201 CMD, uint func)
        {
            byte[] result = null;

            APDUModel model = new APDUModel();
            model.OriginDomain1 = 0xAA;
            model.OriginDomain2 = 0xF5;
            model.infoDomain = 0x02;
            model.SerialNumberDomain = 0xff;
            if (func == 202)
            {
                model.CMD = 201;
            }
            else if (func == 222)
            {
                model.CMD = 221;
            }

            model.checksumDomain = 0x01;
            model.dataDomain = GetRCMD201DataInfo(CMD);          //数据域
            model.LengthDomain = Convert.ToUInt16(9 + model.dataDomain.Length);  //报文长度

            List<byte> lstResult = new List<byte>();
            lstResult.AddRange(APCI(model).ToArray());
            result = lstResult.ToArray();

            APDUModel = model;
            return result;
        }

        /// <summary>
        /// 获取鉴权消息体字节数组
        /// </summary>
        /// <param name="auth"></param>
        /// <returns>鉴权消息体字节数组</returns>
        private byte[] GetRCMD201DataInfo(CMD201 CMD)
        {
            byte[] results = null;
            if (CMD != null)
            {
                List<byte> lstContent = new List<byte>();

                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved1));
                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved2));
                lstContent.AddRange(BitConverter.GetBytes(CMD.ChargNum));
                lstContent.AddRange(ByteUtils.ToByteByHexStr32(CMD.ChargID, 32));
                lstContent.AddRange(BitConverter.GetBytes(CMD.IndexNum));
                lstContent.AddRange(BitConverter.GetBytes(CMD.ValidMark));
                lstContent.AddRange(BitConverter.GetBytes(CMD.InitialCost));
                lstContent.AddRange(BitConverter.GetBytes(CMD.DiscountCost));
                lstContent.AddRange(BitConverter.GetBytes(CMD.NetCost));
                lstContent.AddRange(BitConverter.GetBytes(CMD.Balance));
                lstContent.AddRange(BitConverter.GetBytes(CMD.NetElectricCost));
                lstContent.AddRange(BitConverter.GetBytes(CMD.NetServiceCost));

                results = lstContent.ToArray();
            }
            return results;
        }


        public byte[] SendRCMD203(out APDUModel APDUModel, CMD203 CMD)
        {
            byte[] result = null;

            APDUModel model = new APDUModel();
            model.OriginDomain1 = 0xAA;
            model.OriginDomain2 = 0xF5;
            model.infoDomain = 0x02;
            model.SerialNumberDomain = 0xff;
            model.CMD = 203;
            model.checksumDomain = 0x01;



            model.dataDomain = GetRCMD203DataInfo(CMD);          //数据域
            model.LengthDomain = Convert.ToUInt16(9 + model.dataDomain.Length);  //报文长度

            List<byte> lstResult = new List<byte>();
            lstResult.AddRange(APCI(model).ToArray());
            result = lstResult.ToArray();

            APDUModel = model;
            return result;
        }

        /// <summary>
        /// 获取鉴权消息体字节数组
        /// </summary>
        /// <param name="auth"></param>
        /// <returns>鉴权消息体字节数组</returns>
        private byte[] GetRCMD203DataInfo(CMD203 CMD)
        {
            byte[] results = null;
            if (CMD != null)
            {
                List<byte> lstContent = new List<byte>();

                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved1));
                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved2));
                lstContent.AddRange(BitConverter.GetBytes(CMD.ResCode));
                lstContent.AddRange(BitConverter.GetBytes(CMD.Balance));
                lstContent.AddRange(BitConverter.GetBytes(CMD.SumEleRate));
                lstContent.AddRange(BitConverter.GetBytes(CMD.EleRate));
                lstContent.AddRange(BitConverter.GetBytes(CMD.ChargPassword));
                lstContent.AddRange(BitConverter.GetBytes(CMD.VINSign));
                lstContent.AddRange(BitConverter.GetBytes(CMD.CarIDVerify));
                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved3));
                lstContent.AddRange(ByteUtils.ToByteByHexStr32(CMD.SerialNum, 32));
                lstContent.AddRange(ByteUtils.ToByteByHexStr32(CMD.VIN, 17));
                lstContent.AddRange(BitConverter.GetBytes(CMD.ChargGunNum));

                results = lstContent.ToArray();
            }
            return results;
        }


        public byte[] SendRCMD205(out APDUModel APDUModel, CMD205 CMD)
        {
            byte[] result = null;

            APDUModel model = new APDUModel();
            model.OriginDomain1 = 0xAA;
            model.OriginDomain2 = 0xF5;
            model.infoDomain = 0x02;
            model.SerialNumberDomain = 0xff;
            model.CMD = 205;
            model.checksumDomain = 0x01;




            model.dataDomain = GetRCMD205DataInfo(CMD);          //数据域
            model.LengthDomain = Convert.ToUInt16(9 + model.dataDomain.Length);  //报文长度

            List<byte> lstResult = new List<byte>();
            lstResult.AddRange(APCI(model).ToArray());
            result = lstResult.ToArray();

            APDUModel = model;
            return result;
        }

        /// <summary>
        /// 获取鉴权消息体字节数组
        /// </summary>
        /// <param name="auth"></param>
        /// <returns>鉴权消息体字节数组</returns>
        private byte[] GetRCMD205DataInfo(CMD205 CMD)
        {
            byte[] results = null;
            if (CMD != null)
            {
                List<byte> lstContent = new List<byte>();

                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved1));
                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved2));
                lstContent.AddRange(BitConverter.GetBytes(CMD.ResponseCode));
                lstContent.AddRange(BitConverter.GetBytes(CMD.Balance));

                results = lstContent.ToArray();
            }
            return results;
        }


        public byte[] SendRCMD207(out APDUModel APDUModel, CMD207 CMD)
        {
            byte[] result = null;

            APDUModel model = new APDUModel();
            model.OriginDomain1 = 0xAA;
            model.OriginDomain2 = 0xF5;
            model.infoDomain = 0x02;
            model.SerialNumberDomain = 0xff;
            model.CMD = 207;
            model.checksumDomain = 0x01;




            model.dataDomain = GetRCMD207DataInfo(CMD);          //数据域
            model.LengthDomain = Convert.ToUInt16(9 + model.dataDomain.Length);  //报文长度

            List<byte> lstResult = new List<byte>();
            lstResult.AddRange(APCI(model).ToArray());
            result = lstResult.ToArray();

            APDUModel = model;
            return result;
        }

        /// <summary>
        /// 获取鉴权消息体字节数组
        /// </summary>
        /// <param name="auth"></param>
        /// <returns>鉴权消息体字节数组</returns>
        private byte[] GetRCMD207DataInfo(CMD207 CMD)
        {
            byte[] results = null;
            if (CMD != null)
            {
                List<byte> lstContent = new List<byte>();

                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved1));
                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved2));
                lstContent.AddRange(ByteUtils.ToByteByHexStr32(CMD.ASCIINum, 32));
                lstContent.AddRange(BitConverter.GetBytes(CMD.ChargGunNum));
                lstContent.AddRange(ByteUtils.ToByteByHexStr32(CMD.VINNum, 17));
                lstContent.AddRange(ByteUtils.ToByteByHexStr32(CMD.VINBindAccount, 32));
                lstContent.AddRange(ByteUtils.ToByteByHexStr32(CMD.ChargSerialNum, 32));
                lstContent.AddRange(BitConverter.GetBytes(CMD.VerifyResult));
                lstContent.AddRange(BitConverter.GetBytes(CMD.VerifyCause));
                lstContent.AddRange(BitConverter.GetBytes(CMD.RechBalance));
                lstContent.AddRange(BitConverter.GetBytes(CMD.StopCode));

                results = lstContent.ToArray();
            }
            return results;
        }


        public byte[] SendRCMD209(out APDUModel APDUModel, CMD209 CMD)
        {
            byte[] result = null;

            APDUModel model = new APDUModel();
            model.OriginDomain1 = 0xAA;
            model.OriginDomain2 = 0xF5;
            model.infoDomain = 0x02;
            model.SerialNumberDomain = 0xff;
            model.CMD = 209;
            model.checksumDomain = 0x01;


            model.dataDomain = GetRCMD209DataInfo(CMD);          //数据域
            model.LengthDomain = Convert.ToUInt16(9 + model.dataDomain.Length);  //报文长度

            List<byte> lstResult = new List<byte>();
            lstResult.AddRange(APCI(model).ToArray());
            result = lstResult.ToArray();

            APDUModel = model;
            return result;
        }
        /// <summary>
        /// 获取鉴权消息体字节数组
        /// </summary>
        /// <param name="auth"></param>
        /// <returns>鉴权消息体字节数组</returns>
        private byte[] GetRCMD209DataInfo(CMD209 CMD)
        {
            byte[] results = null;
            if (CMD != null)
            {
                List<byte> lstContent = new List<byte>();

                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved1));
                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved2));
                lstContent.AddRange(ByteUtils.ToByteByHexStr32(CMD.ASCIINum, 32));
                lstContent.AddRange(BitConverter.GetBytes(CMD.ChargGunNum));
                lstContent.AddRange(ByteUtils.ToByteByHexStr32(CMD.VINNum, 17));

                results = lstContent.ToArray();
            }
            return results;
        }

        public byte[] SendRCMD221(out APDUModel APDUModel, CMD221 CMD)
        {
            byte[] result = null;

            APDUModel model = new APDUModel();
            model.OriginDomain1 = 0xAA;
            model.OriginDomain2 = 0xF5;
            model.infoDomain = 0x02;
            model.SerialNumberDomain = 0xff;
            model.CMD = 221;
            model.checksumDomain = 0x01;


            model.dataDomain = GetRCMD221DataInfo(CMD);          //数据域
            model.LengthDomain = Convert.ToUInt16(9 + model.dataDomain.Length);  //报文长度

            List<byte> lstResult = new List<byte>();
            lstResult.AddRange(APCI(model).ToArray());
            result = lstResult.ToArray();

            APDUModel = model;
            return result;
        }
        /// <summary>
        /// 获取鉴权消息体字节数组
        /// </summary>
        /// <param name="auth"></param>
        /// <returns>鉴权消息体字节数组</returns>
        private byte[] GetRCMD221DataInfo(CMD221 CMD)
        {
            byte[] results = null;
            if (CMD != null)
            {
                List<byte> lstContent = new List<byte>();

                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved1));
                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved2));
                lstContent.AddRange(BitConverter.GetBytes(CMD.ChargNum));
                lstContent.AddRange(ByteUtils.ToByteByHexStr(CMD.ChargID));
                lstContent.AddRange(BitConverter.GetBytes(CMD.IndexNum));
                lstContent.AddRange(BitConverter.GetBytes(CMD.ValidMark));
                lstContent.AddRange(BitConverter.GetBytes(CMD.InitialCost));
                lstContent.AddRange(BitConverter.GetBytes(CMD.DiscountCost));
                lstContent.AddRange(BitConverter.GetBytes(CMD.NetCost));
                lstContent.AddRange(BitConverter.GetBytes(CMD.Balance));
                lstContent.AddRange(BitConverter.GetBytes(CMD.NetElectricCost));
                lstContent.AddRange(BitConverter.GetBytes(CMD.NetServiceCost));

                results = lstContent.ToArray();
            }
            return results;
        }

        #endregion

        #region 直流充电桩 BMS 信息数据(预留) 

        public byte[] SendRCMD301(out APDUModel APDUModel, CMD301 CMD)
        {
            byte[] result = null;

            APDUModel model = new APDUModel();
            model.OriginDomain1 = 0xAA;
            model.OriginDomain2 = 0xF5;
            model.infoDomain = 0x02;
            model.SerialNumberDomain = 0xff;
            model.CMD = 301;
            model.checksumDomain = 0x01;



            model.dataDomain = GetRCMD301DataInfo(CMD);          //数据域
            model.LengthDomain = Convert.ToUInt16(9 + model.dataDomain.Length);  //报文长度

            List<byte> lstResult = new List<byte>();
            lstResult.AddRange(APCI(model).ToArray());
            result = lstResult.ToArray();

            APDUModel = model;
            return result;
        }

        /// <summary>
        /// 获取鉴权消息体字节数组
        /// </summary>
        /// <param name="auth"></param>
        /// <returns>鉴权消息体字节数组</returns>
        private byte[] GetRCMD301DataInfo(CMD301 CMD)
        {
            byte[] results = null;
            if (CMD != null)
            {
                List<byte> lstContent = new List<byte>();

                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved1));
                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved2));

                results = lstContent.ToArray();
            }
            return results;
        }


        public byte[] SendRCMD303(out APDUModel APDUModel, CMD303 CMD)
        {
            byte[] result = null;

            APDUModel model = new APDUModel();
            model.OriginDomain1 = 0xAA;
            model.OriginDomain2 = 0xF5;
            model.infoDomain = 0x02;
            model.SerialNumberDomain = 0xff;
            model.CMD = 303;
            model.checksumDomain = 0x01;



            model.dataDomain = GetRCMD303DataInfo(CMD);          //数据域
            model.LengthDomain = Convert.ToUInt16(9 + model.dataDomain.Length);  //报文长度

            List<byte> lstResult = new List<byte>();
            lstResult.AddRange(APCI(model).ToArray());
            result = lstResult.ToArray();

            APDUModel = model;
            return result;
        }

        /// <summary>
        /// 获取鉴权消息体字节数组
        /// </summary>
        /// <param name="auth"></param>
        /// <returns>鉴权消息体字节数组</returns>
        private byte[] GetRCMD303DataInfo(CMD303 CMD)
        {
            byte[] results = null;
            if (CMD != null)
            {
                List<byte> lstContent = new List<byte>();

                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved1));
                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved2));

                results = lstContent.ToArray();
            }
            return results;
        }
        #endregion

        #region 历史记录
        public byte[] SendRCMD401(out APDUModel APDUModel, CMD401 CMD)
        {
            byte[] result = null;

            APDUModel model = new APDUModel();
            model.OriginDomain1 = 0xAA;
            model.OriginDomain2 = 0xF5;
            model.infoDomain = 0x02;
            model.SerialNumberDomain = 0xff;
            model.CMD = 401;
            model.checksumDomain = 0x01;



            model.dataDomain = GetRCMD401DataInfo(CMD);          //数据域
            model.LengthDomain = Convert.ToUInt16(9 + model.dataDomain.Length);  //报文长度

            List<byte> lstResult = new List<byte>();
            lstResult.AddRange(APCI(model).ToArray());
            result = lstResult.ToArray();

            APDUModel = model;
            return result;
        }

        /// <summary>
        /// 获取鉴权消息体字节数组
        /// </summary>
        /// <param name="auth"></param>
        /// <returns>鉴权消息体字节数组</returns>
        private byte[] GetRCMD401DataInfo(CMD401 CMD)
        {
            byte[] results = null;
            if (CMD != null)
            {
                List<byte> lstContent = new List<byte>();

                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved1));
                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved2));
                lstContent.AddRange(BitConverter.GetBytes(CMD.SelectIndex));
                lstContent.AddRange(ByteUtils.ToByteByHexStr(CMD.ChargSerialNum));

                results = lstContent.ToArray();
            }
            return results;
        }
        #endregion

        #region 升级命令
        public byte[] SendRCMD1001(out APDUModel APDUModel, CMD1001 CMD)
        {
            byte[] result = null;

            APDUModel model = new APDUModel();
            model.OriginDomain1 = 0xAA;
            model.OriginDomain2 = 0xF5;
            model.infoDomain = 0x02;
            model.SerialNumberDomain = 0xff;
            model.CMD = 1001;
            model.checksumDomain = 0x01;



            model.dataDomain = GetRCMD1001DataInfo(CMD);          //数据域
            model.LengthDomain = Convert.ToUInt16(9 + model.dataDomain.Length);  //报文长度

            List<byte> lstResult = new List<byte>();
            lstResult.AddRange(APCI(model).ToArray());
            result = lstResult.ToArray();

            APDUModel = model;
            return result;
        }

        /// <summary>
        /// 获取鉴权消息体字节数组
        /// </summary>
        /// <param name="auth"></param>
        /// <returns>鉴权消息体字节数组</returns>
        private byte[] GetRCMD1001DataInfo(CMD1001 CMD)
        {
            byte[] results = null;
            if (CMD != null)
            {
                List<byte> lstContent = new List<byte>();

                lstContent.AddRange(BitConverter.GetBytes(CMD.CInstruction));

                results = lstContent.ToArray();
            }
            return results;
        }

        public byte[] SendRCMD1003(out APDUModel APDUModel, CMD1003 CMD)
        {
            byte[] result = null;

            APDUModel model = new APDUModel();
            model.OriginDomain1 = 0xAA;
            model.OriginDomain2 = 0xF5;
            model.infoDomain = 0x02;
            model.SerialNumberDomain = 0xff;
            model.CMD = 1003;
            model.checksumDomain = 0x01;



            model.dataDomain = GetRCMD1003DataInfo(CMD);          //数据域
            model.LengthDomain = Convert.ToUInt16(9 + model.dataDomain.Length);  //报文长度

            List<byte> lstResult = new List<byte>();
            lstResult.AddRange(APCI(model).ToArray());
            result = lstResult.ToArray();

            APDUModel = model;
            return result;
        }

        /// <summary>
        /// 获取鉴权消息体字节数组
        /// </summary>
        /// <param name="auth"></param>
        /// <returns>鉴权消息体字节数组</returns>
        private byte[] GetRCMD1003DataInfo(CMD1003 CMD)
        {
            byte[] results = null;
            if (CMD != null)
            {
                List<byte> lstContent = new List<byte>();

                lstContent.AddRange(Encoding.ASCII.GetBytes(CMD.Filename));

                results = lstContent.ToArray();
            }
            return results;
        }

        public byte[] SendRCMD1005(out APDUModel APDUModel, CMD1005 CMD)
        {
            byte[] result = null;

            APDUModel model = new APDUModel();
            model.OriginDomain1 = 0xAA;
            model.OriginDomain2 = 0xF5;
            model.infoDomain = 0x02;
            model.SerialNumberDomain = 0xff;
            model.CMD = 1005;
            model.checksumDomain = 0x01;



            model.dataDomain = GetRCMD1005DataInfo(CMD);          //数据域
            model.LengthDomain = Convert.ToUInt16(9 + model.dataDomain.Length);  //报文长度

            List<byte> lstResult = new List<byte>();
            lstResult.AddRange(APCI(model).ToArray());
            result = lstResult.ToArray();

            APDUModel = model;
            return result;
        }

        /// <summary>
        /// 获取鉴权消息体字节数组
        /// </summary>
        /// <param name="auth"></param>
        /// <returns>鉴权消息体字节数组</returns>
        private byte[] GetRCMD1005DataInfo(CMD1005 CMD)
        {
            byte[] results = null;
            if (CMD != null)
            {
                List<byte> lstContent = new List<byte>();

                lstContent.AddRange(BitConverter.GetBytes(CMD.FileLength));

                results = lstContent.ToArray();
            }
            return results;
        }

        public byte[] SendRCMD1007(out APDUModel APDUModel, CMD1007 CMD)
        {
            byte[] result = null;

            APDUModel model = new APDUModel();
            model.OriginDomain1 = 0xAA;
            model.OriginDomain2 = 0xF5;
            model.infoDomain = 0x02;
            model.SerialNumberDomain = 0xff;
            model.CMD = 1007;
            model.checksumDomain = 0x01;



            model.dataDomain = GetRCMD1007DataInfo(CMD);          //数据域
            model.LengthDomain = Convert.ToUInt16(9 + model.dataDomain.Length);  //报文长度

            List<byte> lstResult = new List<byte>();
            lstResult.AddRange(APCI(model).ToArray());
            result = lstResult.ToArray();

            APDUModel = model;
            return result;
        }

        /// <summary>
        /// 获取鉴权消息体字节数组
        /// </summary>
        /// <param name="auth"></param>
        /// <returns>鉴权消息体字节数组</returns>
        private byte[] GetRCMD1007DataInfo(CMD1007 CMD)
        {
            byte[] results = null;
            if (CMD != null)
            {
                List<byte> lstContent = new List<byte>();

                lstContent.AddRange(ByteUtils.ToByteByHexStr(CMD.UpFileData));

                results = lstContent.ToArray();
            }
            return results;
        }

        public byte[] SendRCMD1009(out APDUModel APDUModel, CMD1009 CMD)
        {
            byte[] result = null;

            APDUModel model = new APDUModel();
            model.OriginDomain1 = 0xAA;
            model.OriginDomain2 = 0xF5;
            model.infoDomain = 0x02;
            model.SerialNumberDomain = 0xff;
            model.CMD = 1009;
            model.checksumDomain = 0x01;



            model.dataDomain = GetRCMD1009DataInfo(CMD);          //数据域
            model.LengthDomain = Convert.ToUInt16(9 + model.dataDomain.Length);  //报文长度

            List<byte> lstResult = new List<byte>();
            lstResult.AddRange(APCI(model).ToArray());
            result = lstResult.ToArray();

            APDUModel = model;
            return result;
        }

        /// <summary>
        /// 获取鉴权消息体字节数组
        /// </summary>
        /// <param name="auth"></param>
        /// <returns>鉴权消息体字节数组</returns>
        private byte[] GetRCMD1009DataInfo(CMD1009 CMD)
        {
            byte[] results = null;
            if (CMD != null)
            {
                List<byte> lstContent = new List<byte>();

                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved1));

                results = lstContent.ToArray();
            }
            return results;
        }


        public byte[] SendRCMD1011(out APDUModel APDUModel, CMD1011 CMD)
        {
            byte[] result = null;

            APDUModel model = new APDUModel();
            model.OriginDomain1 = 0xAA;
            model.OriginDomain2 = 0xF5;
            model.infoDomain = 0x02;
            model.SerialNumberDomain = 0xff;
            model.CMD = 1011;
            model.checksumDomain = 0x01;



            model.dataDomain = GetRCMD1011DataInfo(CMD);          //数据域
            model.LengthDomain = Convert.ToUInt16(9 + model.dataDomain.Length);  //报文长度

            List<byte> lstResult = new List<byte>();
            lstResult.AddRange(APCI(model).ToArray());
            result = lstResult.ToArray();

            APDUModel = model;
            return result;
        }

        /// <summary>
        /// 获取鉴权消息体字节数组
        /// </summary>
        /// <param name="auth"></param>
        /// <returns>鉴权消息体字节数组</returns>
        private byte[] GetRCMD1011DataInfo(CMD1011 CMD)
        {
            byte[] results = null;
            if (CMD != null)
            {
                List<byte> lstContent = new List<byte>();

                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved1));

                results = lstContent.ToArray();
            }
            return results;
        }

        public byte[] SendRCMD1021(out APDUModel APDUModel, CMD1021 CMD)
        {
            byte[] result = null;

            APDUModel model = new APDUModel();
            model.OriginDomain1 = 0xAA;
            model.OriginDomain2 = 0xF5;
            model.infoDomain = 0x02;
            model.SerialNumberDomain = 0xff;
            model.CMD = 1021;
            model.checksumDomain = 0x01;



            model.dataDomain = GetRCMD1021DataInfo(CMD);          //数据域
            model.LengthDomain = Convert.ToUInt16(9 + model.dataDomain.Length);  //报文长度

            List<byte> lstResult = new List<byte>();
            lstResult.AddRange(APCI(model).ToArray());
            result = lstResult.ToArray();

            APDUModel = model;
            return result;
        }

        /// <summary>
        /// 获取鉴权消息体字节数组
        /// </summary>
        /// <param name="auth"></param>
        /// <returns>鉴权消息体字节数组</returns>
        private byte[] GetRCMD1021DataInfo(CMD1021 CMD)
        {
            byte[] results = null;
            if (CMD != null)
            {
                List<byte> lstContent = new List<byte>();

                lstContent.AddRange(BitConverter.GetBytes(CMD.ResponseResult));
                lstContent.AddRange(Encoding.UTF8.GetBytes(CMD.ResponsExplain));

                results = lstContent.ToArray();
            }
            return results;
        }

        #endregion

        #region 与计费策略相关的指令

        public byte[] SendRCMD1101(out APDUModel APDUModel)
        {
            byte[] result = null;

            APDUModel model = new APDUModel();
            model.OriginDomain1 = 0xAA;
            model.OriginDomain2 = 0xF5;
            model.infoDomain = 0x02;
            model.SerialNumberDomain = 0xff;
            model.CMD = 1101;
            model.checksumDomain = 0x01;

            CMD1101 CMD = new CMD1101();

            model.dataDomain = GetRCMD1101DataInfo(CMD);          //数据域
            model.LengthDomain = Convert.ToUInt16(9 + model.dataDomain.Length);  //报文长度

            List<byte> lstResult = new List<byte>();
            lstResult.AddRange(APCI(model).ToArray());
            result = lstResult.ToArray();

            APDUModel = model;
            return result;
        }

        /// <summary>
        /// 获取鉴权消息体字节数组
        /// </summary>
        /// <param name="auth"></param>
        /// <returns>鉴权消息体字节数组</returns>
        private byte[] GetRCMD1101DataInfo(CMD1101 CMD)
        {
            byte[] results = null;
            if (CMD != null)
            {
                List<byte> lstContent = new List<byte>();

                results = lstContent.ToArray();
            }
            return results;
        }


        public byte[] SendRCMD1103(out APDUModel APDUModel, CMD1103 CMD)
        {
            byte[] result;

            APDUModel model = new APDUModel();
            model.OriginDomain1 = 0xAA;
            model.OriginDomain2 = 0xF5;
            model.infoDomain = 0x02;
            model.SerialNumberDomain = 0xff;
            model.CMD = 1103;
            model.checksumDomain = 0x01;

            model.dataDomain = GetRCMD1103DataInfo(CMD);          //数据域
            model.LengthDomain = Convert.ToUInt16(9 + model.dataDomain.Length);  //报文长度

            List<byte> lstResult = new List<byte>();
            lstResult.AddRange(APCI(model).ToArray());
            result = lstResult.ToArray();

            APDUModel = model;
            return result;
        }

        /// <summary>
        /// 获取鉴权消息体字节数组
        /// </summary>
        /// <param name="auth"></param>
        /// <returns>鉴权消息体字节数组</returns>
        private byte[] GetRCMD1103DataInfo(CMD1103 CMD)
        {
            byte[] results = null;
            if (CMD != null)
            {
                List<byte> lstContent = new List<byte>();

                lstContent.Add(CMD.StartHour1);
                lstContent.Add(CMD.STartMin1);
                lstContent.Add(CMD.EndHour1);
                lstContent.Add(CMD.EndMin1);
                lstContent.AddRange(BitConverter.GetBytes(CMD.Rate1));

                lstContent.Add(CMD.StartHour2);
                lstContent.Add(CMD.STartMin2);
                lstContent.Add(CMD.EndHour2);
                lstContent.Add(CMD.EndMin2);
                lstContent.AddRange(BitConverter.GetBytes(CMD.Rate2));

                lstContent.Add(CMD.StartHour3);
                lstContent.Add(CMD.STartMin3);
                lstContent.Add(CMD.EndHour3);
                lstContent.Add(CMD.EndMin3);
                lstContent.AddRange(BitConverter.GetBytes(CMD.Rate3));

                lstContent.Add(CMD.StartHour4);
                lstContent.Add(CMD.STartMin4);
                lstContent.Add(CMD.EndHour4);
                lstContent.Add(CMD.EndMin4);
                lstContent.AddRange(BitConverter.GetBytes(CMD.Rate4));

                lstContent.Add(CMD.StartHour5);
                lstContent.Add(CMD.STartMin5);
                lstContent.Add(CMD.EndHour5);
                lstContent.Add(CMD.EndMin5);
                lstContent.AddRange(BitConverter.GetBytes(CMD.Rate5));

                lstContent.Add(CMD.StartHour6);
                lstContent.Add(CMD.STartMin6);
                lstContent.Add(CMD.EndHour6);
                lstContent.Add(CMD.EndMin6);
                lstContent.AddRange(BitConverter.GetBytes(CMD.Rate6));

                lstContent.Add(CMD.StartHour7);
                lstContent.Add(CMD.STartMin7);
                lstContent.Add(CMD.EndHour7);
                lstContent.Add(CMD.EndMin7);
                lstContent.AddRange(BitConverter.GetBytes(CMD.Rate7));

                lstContent.Add(CMD.StartHour8);
                lstContent.Add(CMD.STartMin8);
                lstContent.Add(CMD.EndHour8);
                lstContent.Add(CMD.EndMin8);
                lstContent.AddRange(BitConverter.GetBytes(CMD.Rate8));

                lstContent.Add(CMD.StartHour9);
                lstContent.Add(CMD.STartMin9);
                lstContent.Add(CMD.EndHour9);
                lstContent.Add(CMD.EndMin9);
                lstContent.AddRange(BitConverter.GetBytes(CMD.Rate9));

                lstContent.Add(CMD.StartHour10);
                lstContent.Add(CMD.STartMin10);
                lstContent.Add(CMD.EndHour10);
                lstContent.Add(CMD.EndMin10);
                lstContent.AddRange(BitConverter.GetBytes(CMD.Rate10));

                lstContent.Add(CMD.StartHour11);
                lstContent.Add(CMD.STartMin11);
                lstContent.Add(CMD.EndHour11);
                lstContent.Add(CMD.EndMin11);
                lstContent.AddRange(BitConverter.GetBytes(CMD.Rate11));

                lstContent.Add(CMD.StartHour12);
                lstContent.Add(CMD.STartMin12);
                lstContent.Add(CMD.EndHour12);
                lstContent.Add(CMD.EndMin12);
                lstContent.AddRange(BitConverter.GetBytes(CMD.Rate12));

                results = lstContent.ToArray();
            }
            return results;
        }

        public byte[] SendRCMD1105(out APDUModel APDUModel, CMD1105 CMD)
        {
            byte[] result = null;

            APDUModel model = new APDUModel();
            model.OriginDomain1 = 0xAA;
            model.OriginDomain2 = 0xF5;
            model.infoDomain = 0x02;
            model.SerialNumberDomain = 0xff;
            model.CMD = 1105;
            model.checksumDomain = 0x01;

            model.dataDomain = GetRCMD1105DataInfo(CMD);          //数据域
            model.LengthDomain = Convert.ToUInt16(9 + model.dataDomain.Length);  //报文长度

            List<byte> lstResult = new List<byte>();
            lstResult.AddRange(APCI(model).ToArray());
            result = lstResult.ToArray();

            APDUModel = model;
            return result;
        }

        /// <summary>
        /// 获取鉴权消息体字节数组
        /// </summary>
        /// <param name="auth"></param>
        /// <returns>鉴权消息体字节数组</returns>
        private byte[] GetRCMD1105DataInfo(CMD1105 CMD)
        {
            byte[] results = null;
            if (CMD != null)
            {
                List<byte> lstContent = new List<byte>();

                lstContent.Add(CMD.StartHour1);
                lstContent.Add(CMD.STartMin1);
                lstContent.Add(CMD.EndHour1);
                lstContent.Add(CMD.EndMin1);
                lstContent.AddRange(BitConverter.GetBytes(CMD.Rate1));
                lstContent.AddRange(BitConverter.GetBytes(CMD.reserveRate1));

                lstContent.Add(CMD.StartHour2);
                lstContent.Add(CMD.STartMin2);
                lstContent.Add(CMD.EndHour2);
                lstContent.Add(CMD.EndMin2);
                lstContent.AddRange(BitConverter.GetBytes(CMD.Rate2));
                lstContent.AddRange(BitConverter.GetBytes(CMD.reserveRate2));

                lstContent.Add(CMD.StartHour3);
                lstContent.Add(CMD.STartMin3);
                lstContent.Add(CMD.EndHour3);
                lstContent.Add(CMD.EndMin3);
                lstContent.AddRange(BitConverter.GetBytes(CMD.Rate3));
                lstContent.AddRange(BitConverter.GetBytes(CMD.reserveRate3));

                lstContent.Add(CMD.StartHour4);
                lstContent.Add(CMD.STartMin4);
                lstContent.Add(CMD.EndHour4);
                lstContent.Add(CMD.EndMin4);
                lstContent.AddRange(BitConverter.GetBytes(CMD.Rate4));
                lstContent.AddRange(BitConverter.GetBytes(CMD.reserveRate4));

                lstContent.Add(CMD.StartHour5);
                lstContent.Add(CMD.STartMin5);
                lstContent.Add(CMD.EndHour5);
                lstContent.Add(CMD.EndMin5);
                lstContent.AddRange(BitConverter.GetBytes(CMD.Rate5));
                lstContent.AddRange(BitConverter.GetBytes(CMD.reserveRate5));

                lstContent.Add(CMD.StartHour6);
                lstContent.Add(CMD.STartMin6);
                lstContent.Add(CMD.EndHour6);
                lstContent.Add(CMD.EndMin6);
                lstContent.AddRange(BitConverter.GetBytes(CMD.Rate6));
                lstContent.AddRange(BitConverter.GetBytes(CMD.reserveRate6));

                lstContent.Add(CMD.StartHour7);
                lstContent.Add(CMD.STartMin7);
                lstContent.Add(CMD.EndHour7);
                lstContent.Add(CMD.EndMin7);
                lstContent.AddRange(BitConverter.GetBytes(CMD.Rate7));
                lstContent.AddRange(BitConverter.GetBytes(CMD.reserveRate7));

                lstContent.Add(CMD.StartHour8);
                lstContent.Add(CMD.STartMin8);
                lstContent.Add(CMD.EndHour8);
                lstContent.Add(CMD.EndMin8);
                lstContent.AddRange(BitConverter.GetBytes(CMD.Rate8));
                lstContent.AddRange(BitConverter.GetBytes(CMD.reserveRate8));

                lstContent.Add(CMD.StartHour9);
                lstContent.Add(CMD.STartMin9);
                lstContent.Add(CMD.EndHour9);
                lstContent.Add(CMD.EndMin9);
                lstContent.AddRange(BitConverter.GetBytes(CMD.Rate9));
                lstContent.AddRange(BitConverter.GetBytes(CMD.reserveRate9));

                lstContent.Add(CMD.StartHour10);
                lstContent.Add(CMD.STartMin10);
                lstContent.Add(CMD.EndHour10);
                lstContent.Add(CMD.EndMin10);
                lstContent.AddRange(BitConverter.GetBytes(CMD.Rate10));
                lstContent.AddRange(BitConverter.GetBytes(CMD.reserveRate10));

                lstContent.Add(CMD.StartHour11);
                lstContent.Add(CMD.STartMin11);
                lstContent.Add(CMD.EndHour11);
                lstContent.Add(CMD.EndMin11);
                lstContent.AddRange(BitConverter.GetBytes(CMD.Rate11));
                lstContent.AddRange(BitConverter.GetBytes(CMD.reserveRate11));

                lstContent.Add(CMD.StartHour12);
                lstContent.Add(CMD.STartMin12);
                lstContent.Add(CMD.EndHour12);
                lstContent.Add(CMD.EndMin12);
                lstContent.AddRange(BitConverter.GetBytes(CMD.Rate12));
                lstContent.AddRange(BitConverter.GetBytes(CMD.reserveRate12));

                results = lstContent.ToArray();
            }
            return results;
        }

        public byte[] SendRCMD1107(out APDUModel APDUModel)
        {
            byte[] result = null;

            APDUModel model = new APDUModel();
            model.OriginDomain1 = 0xAA;
            model.OriginDomain2 = 0xF5;
            model.infoDomain = 0x02;
            model.SerialNumberDomain = 0xff;
            model.CMD = 1107;
            model.checksumDomain = 0x01;

            CMD1107 CMD = new CMD1107();

            model.dataDomain = GetRCMD1107DataInfo(CMD);          //数据域
            model.LengthDomain = Convert.ToUInt16(9 + model.dataDomain.Length);  //报文长度

            List<byte> lstResult = new List<byte>();
            lstResult.AddRange(APCI(model).ToArray());
            result = lstResult.ToArray();

            APDUModel = model;
            return result;
        }

        /// <summary>
        /// 获取鉴权消息体字节数组
        /// </summary>
        /// <param name="auth"></param>
        /// <returns>鉴权消息体字节数组</returns>
        private byte[] GetRCMD1107DataInfo(CMD1107 CMD)
        {
            byte[] results = null;
            if (CMD != null)
            {
                List<byte> lstContent = new List<byte>();

                results = lstContent.ToArray();
            }
            return results;
        }

        #endregion

        #region 白名单报文

        public byte[] SendRCMD1301(out APDUModel APDUModel, CMD1301 CMD)
        {
            byte[] result = null;

            APDUModel model = new APDUModel();
            model.OriginDomain1 = 0xAA;
            model.OriginDomain2 = 0xF5;
            model.infoDomain = 0x02;
            model.SerialNumberDomain = 0xff;
            model.CMD = 1301;
            model.checksumDomain = 0x01;

            model.dataDomain = GetRCMD1301DataInfo(CMD);          //数据域
            model.LengthDomain = Convert.ToUInt16(9 + model.dataDomain.Length);  //报文长度

            List<byte> lstResult = new List<byte>();
            lstResult.AddRange(APCI(model).ToArray());
            result = lstResult.ToArray();

            APDUModel = model;
            return result;
        }

        /// <summary>
        /// 针对CMD1301 充电卡号 不足30byte补\0
        /// </summary>
        /// <param name="byteArray"></param>
        /// <returns></returns>
        public byte[] AddByteArray(byte[] byteArray, int len)
        {
            byte[] result = new byte[len];
            if (byteArray != null)
            {
                if (byteArray.Length <= len)
                {
                    Array.Copy(byteArray, result, byteArray.Length);
                }
            }
            return result;
        }


        /// <summary>
        /// 获取鉴权消息体字节数组
        /// 白名单1-充电卡号 32byte\2-VIN码 17byte
        /// </summary>
        /// <param name="auth"></param>
        /// <returns>鉴权消息体字节数组</returns>
        private byte[] GetRCMD1301DataInfo(CMD1301 CMD)
        {
            byte[] results = null;
            if (CMD != null)
            {
                List<byte> lstContent = new List<byte>();
                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved1));
                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved2));
                lstContent.AddRange(AddByteArray(Encoding.ASCII.GetBytes(CMD.ASCIINum), 32));
                lstContent.Add(CMD.WhitelistType);
                lstContent.Add(CMD.Operate);
                lstContent.AddRange(BitConverter.GetBytes(CMD.WhitelistVersioNum));
                //操作为查询 即=4，后面字段不需要
                if (CMD.Operate != 4)
                {
                    lstContent.AddRange(BitConverter.GetBytes(CMD.WhitelistNum));
                    if (CMD.WhitelistType == 1)
                    {
                        lstContent.AddRange(AddByteArray(Encoding.ASCII.GetBytes(CMD.VINCarID01), 32));
                        lstContent.AddRange(AddByteArray(Encoding.ASCII.GetBytes(CMD.VINCarID02), 32));
                        lstContent.AddRange(AddByteArray(Encoding.ASCII.GetBytes(CMD.VINCarID03), 32));
                        lstContent.AddRange(AddByteArray(Encoding.ASCII.GetBytes(CMD.VINCarID04), 32));
                        lstContent.AddRange(AddByteArray(Encoding.ASCII.GetBytes(CMD.VINCarID05), 32));
                        lstContent.AddRange(AddByteArray(Encoding.ASCII.GetBytes(CMD.VINCarID06), 32));
                        lstContent.AddRange(AddByteArray(Encoding.ASCII.GetBytes(CMD.VINCarID07), 32));
                        lstContent.AddRange(AddByteArray(Encoding.ASCII.GetBytes(CMD.VINCarID08), 32));
                        lstContent.AddRange(AddByteArray(Encoding.ASCII.GetBytes(CMD.VINCarID09), 32));
                        lstContent.AddRange(AddByteArray(Encoding.ASCII.GetBytes(CMD.VINCarID10), 32));
                    }
                    else
                    {
                        lstContent.AddRange(AddByteArray(Encoding.ASCII.GetBytes(CMD.VINCarID01), 17));
                        lstContent.AddRange(AddByteArray(Encoding.ASCII.GetBytes(CMD.VINCarID02), 17));
                        lstContent.AddRange(AddByteArray(Encoding.ASCII.GetBytes(CMD.VINCarID03), 17));
                        lstContent.AddRange(AddByteArray(Encoding.ASCII.GetBytes(CMD.VINCarID04), 17));
                        lstContent.AddRange(AddByteArray(Encoding.ASCII.GetBytes(CMD.VINCarID05), 17));
                        lstContent.AddRange(AddByteArray(Encoding.ASCII.GetBytes(CMD.VINCarID06), 17));
                        lstContent.AddRange(AddByteArray(Encoding.ASCII.GetBytes(CMD.VINCarID07), 17));
                        lstContent.AddRange(AddByteArray(Encoding.ASCII.GetBytes(CMD.VINCarID08), 17));
                        lstContent.AddRange(AddByteArray(Encoding.ASCII.GetBytes(CMD.VINCarID09), 17));
                        lstContent.AddRange(AddByteArray(Encoding.ASCII.GetBytes(CMD.VINCarID10), 17));
                    }
                }
                results = lstContent.ToArray();
            }
            return results;
        }
        #endregion

        #region FTP 远程升级和 FTP 方式日志上传

        public byte[] SendRCMD1401(out APDUModel APDUModel, CMD1401 CMD)
        {
            byte[] result = null;

            APDUModel model = new APDUModel();
            model.OriginDomain1 = 0xAA;
            model.OriginDomain2 = 0xF5;
            model.infoDomain = 0x02;
            model.SerialNumberDomain = 0xff;
            model.CMD = 1401;
            model.checksumDomain = 0x01;

            model.dataDomain = GetRCMD1401DataInfo(CMD);          //数据域
            model.LengthDomain = Convert.ToUInt16(9 + model.dataDomain.Length);  //报文长度

            List<byte> lstResult = new List<byte>();
            lstResult.AddRange(APCI(model).ToArray());
            result = lstResult.ToArray();

            APDUModel = model;
            return result;
        }

        /// <summary>
        /// 获取鉴权消息体字节数组
        /// </summary>
        /// <param name="auth"></param>
        /// <returns>鉴权消息体字节数组</returns>
        private byte[] GetRCMD1401DataInfo(CMD1401 CMD)
        {
            byte[] results = null;
            if (CMD != null)
            {
                List<byte> lstContent = new List<byte>();
                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved1));
                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved2));
                lstContent.AddRange(BitConverter.GetBytes((ushort)(Convert.ToSingle(CMD.UpFileVersioNum) * 100)));

                lstContent.AddRange(AddByteArray(Encoding.ASCII.GetBytes(CMD.ServerIP), 32));
                lstContent.AddRange(AddByteArray(Encoding.ASCII.GetBytes(CMD.UserName), 16));
                lstContent.AddRange(AddByteArray(Encoding.ASCII.GetBytes(CMD.Password), 16));
                lstContent.AddRange(AddByteArray(Encoding.ASCII.GetBytes(CMD.DownloadPath), 64));

                lstContent.Add(CMD.ExecutiveMode);
                lstContent.Add(CMD.DeviceType);

                results = lstContent.ToArray();
            }
            return results;
        }


        public byte[] SendRCMD1406(out APDUModel APDUModel, CMD1406 CMD)
        {
            byte[] result;

            APDUModel model = new APDUModel();
            model.OriginDomain1 = 0xAA;
            model.OriginDomain2 = 0xF5;
            model.infoDomain = 0x02;
            model.SerialNumberDomain = 0xff;
            model.CMD = 1406;
            model.checksumDomain = 0x01;

            model.dataDomain = GetRCMD1406DataInfo(CMD);          //数据域
            model.LengthDomain = Convert.ToUInt16(9 + model.dataDomain.Length);  //报文长度

            List<byte> lstResult = new List<byte>();
            lstResult.AddRange(APCI(model).ToArray());
            result = lstResult.ToArray();

            APDUModel = model;
            return result;
        }

        /// <summary>
        /// 获取鉴权消息体字节数组
        /// </summary>
        /// <param name="auth"></param>
        /// <returns>鉴权消息体字节数组</returns>
        private byte[] GetRCMD1406DataInfo(CMD1406 CMD)
        {
            byte[] results = null;
            if (CMD != null)
            {
                List<byte> lstContent = new List<byte>();
                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved1));
                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved2));
                lstContent.Add(CMD.LogType);

                lstContent.AddRange(AddByteArray(Encoding.ASCII.GetBytes(CMD.ServerIP), 32));
                lstContent.AddRange(AddByteArray(Encoding.ASCII.GetBytes(CMD.UserName), 16));
                lstContent.AddRange(AddByteArray(Encoding.ASCII.GetBytes(CMD.Password), 16));
                lstContent.AddRange(AddByteArray(Encoding.ASCII.GetBytes(CMD.LogPath), 32));
                lstContent.Add(CMD.ExecutiveMode);

                results = lstContent.ToArray();
            }
            return results;
        }
        #endregion

        #region 协议方式日志上传

        public byte[] SendRCMD1502(out APDUModel APDUModel, CMD1502 CMD)
        {
            byte[] result = null;

            APDUModel model = new APDUModel();
            model.OriginDomain1 = 0xAA;
            model.OriginDomain2 = 0xF5;
            model.infoDomain = 0x02;
            model.SerialNumberDomain = 0xff;
            model.CMD = 1502;
            model.checksumDomain = 0x01;


            model.dataDomain = GetRCMD1502DataInfo(CMD);          //数据域
            model.LengthDomain = Convert.ToUInt16(9 + model.dataDomain.Length);  //报文长度

            List<byte> lstResult = new List<byte>();
            lstResult.AddRange(APCI(model).ToArray());
            result = lstResult.ToArray();

            APDUModel = model;
            return result;
        }

        /// <summary>
        /// 获取鉴权消息体字节数组
        /// </summary>
        /// <param name="auth"></param>
        /// <returns>鉴权消息体字节数组</returns>
        private byte[] GetRCMD1502DataInfo(CMD1502 CMD)
        {
            byte[] results = null;
            if (CMD != null)
            {
                List<byte> lstContent = new List<byte>();
                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved1));
                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved2));
                lstContent.AddRange(BitConverter.GetBytes(CMD.AnswerCode));

                results = lstContent.ToArray();
            }
            return results;
        }


        public byte[] SendRCMD1504(out APDUModel APDUModel, CMD1504 CMD)
        {
            byte[] result = null;

            APDUModel model = new APDUModel();
            model.OriginDomain1 = 0xAA;
            model.OriginDomain2 = 0xF5;
            model.infoDomain = 0x02;
            model.SerialNumberDomain = 0xff;
            model.CMD = 1504;
            model.checksumDomain = 0x01;

            model.dataDomain = GetRCMD1504DataInfo(CMD);          //数据域
            model.LengthDomain = Convert.ToUInt16(9 + model.dataDomain.Length);  //报文长度

            List<byte> lstResult = new List<byte>();
            lstResult.AddRange(APCI(model).ToArray());
            result = lstResult.ToArray();

            APDUModel = model;
            return result;
        }

        /// <summary>
        /// 获取鉴权消息体字节数组
        /// </summary>
        /// <param name="auth"></param>
        /// <returns>鉴权消息体字节数组</returns>
        private byte[] GetRCMD1504DataInfo(CMD1504 CMD)
        {
            byte[] results = null;
            if (CMD != null)
            {
                List<byte> lstContent = new List<byte>();
                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved1));
                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved2));
                lstContent.AddRange(BitConverter.GetBytes(CMD.Sign));
                lstContent.AddRange(BitConverter.GetBytes(CMD.ReceiveMessageNum));

                results = lstContent.ToArray();
            }
            return results;
        }


        public byte[] SendRCMD1506(out APDUModel APDUModel, CMD1506 CMD)
        {
            byte[] result = null;

            APDUModel model = new APDUModel();
            model.OriginDomain1 = 0xAA;
            model.OriginDomain2 = 0xF5;
            model.infoDomain = 0x02;
            model.SerialNumberDomain = 0xff;
            model.CMD = 1506;
            model.checksumDomain = 0x01;


            model.dataDomain = GetRCMD1506DataInfo(CMD);          //数据域
            model.LengthDomain = Convert.ToUInt16(9 + model.dataDomain.Length);  //报文长度

            List<byte> lstResult = new List<byte>();
            lstResult.AddRange(APCI(model).ToArray());
            result = lstResult.ToArray();

            APDUModel = model;
            return result;
        }

        /// <summary>
        /// 获取鉴权消息体字节数组
        /// </summary>
        /// <param name="auth"></param>
        /// <returns>鉴权消息体字节数组</returns>
        private byte[] GetRCMD1506DataInfo(CMD1506 CMD)
        {
            byte[] results = null;
            if (CMD != null)
            {
                List<byte> lstContent = new List<byte>();
                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved1));
                lstContent.AddRange(BitConverter.GetBytes(CMD.Reserved2));

                results = lstContent.ToArray();
            }
            return results;
        }
        #endregion

        List<byte> APCI(APDUModel baseApci)
        {
            List<byte> lstResult = null;
            if (baseApci != null)
            {
                lstResult = new List<byte>();
                //起始域
                lstResult.Add(baseApci.OriginDomain1);
                lstResult.Add(baseApci.OriginDomain2);
                //长度域
                byte[] packLens = BitConverter.GetBytes(baseApci.LengthDomain);
                lstResult.AddRange(packLens);
                //信息域                
                lstResult.Add(baseApci.infoDomain);
                //序列号域
                lstResult.Add(baseApci.SerialNumberDomain);
                //源地址
                byte[] packSrcs = BitConverter.GetBytes(baseApci.CMD);
                lstResult.AddRange(packSrcs);
                //数据域
                lstResult.AddRange(baseApci.dataDomain);

                baseApci.checksumDomain = checksumDomain(lstResult.ToArray());
                //校验和域
                lstResult.Add(baseApci.checksumDomain);
            }
            return lstResult;
        }
        /// <summary>
        /// 数据包发送-计算校验和
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static byte checksumDomain(byte[] data)
        {
            int checksum = 0;

            for (int i = 6; i < data.Count(); i++)//这里没校验域所以不减一
            {
                checksum += data[i];
            }

            //foreach (byte b in data)
            //{
            //    checksum += b;
            //}
            // 取校验和的低8位  
            return (byte)(checksum & 0xFF);
        }
    }
}
