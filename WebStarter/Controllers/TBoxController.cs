using log4net;
using Microsoft.AspNetCore.Mvc;
using Service.Api.Resp;
using Service.TBox.Server;
using Service.TBox.Service;
using WebStarter.Dto.Resp;

namespace WebStarter.Controllers;

/// <summary>
/// 车辆管理
/// </summary>
[ApiController]
[Route("[controller]")]
public class TBoxController : ControllerBase
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(TBoxController));

    /// <summary>
    /// 连接车辆
    /// </summary>
    /// <param name="carNo">vin码</param>
    /// <returns></returns>
    [HttpGet("connect/{carNo}")]
    public bool Connect(string carNo)
    {
        Log.Info($"Connect {carNo}");
        TBoxServerMgr.Server.StartSendVin(carNo);
        return TBoxServerMgr.Server != null && TBoxServerMgr.Server.BatteryNo()!=null;
    }

    /// <summary>
    /// 加锁
    /// </summary>
    /// <param name="carNo">vin码</param>
    /// <returns>"0：未解锁未上锁  1：解锁成功  2：上锁成功  3：无效数据 其他状态无效" </returns>
    [HttpGet("lock/{carNo}")]
    public bool Lock(string carNo)
    {
        Log.Info($"Lock {carNo}");
        TBoxServerMgr.Server?.StartSendLock(1);
        return TBoxServerMgr.Server?.LockStatusMsg?.LockStatus==2;
    }

    /// <summary>
    /// 解锁
    /// </summary>
    /// <param name="carNo">vin码</param>
    /// <returns>发送状态</returns>
    [HttpGet("unLock/{carNo}")]
    public bool UnLock(string carNo)
    {
        Log.Info($"UnLock {carNo}");
        TBoxServerMgr.Server?.StartSendLock(2);
        if (TBoxService.GetHnYQCarInfo(carNo).CarInfo.CarVin != carNo)
        {
            Connect(carNo);
        }
        return TBoxServerMgr.Server?.LockStatusMsg?.LockStatus ==1;
    }

    /// <summary>
    /// 获取车辆信息
    /// </summary>
    /// <returns></returns>
    [HttpGet("getCarInfo/{carNo}")]
    public CarInfoResp GetCarInfo(string carNo)
    {
        Log.Info($"getCarInfo {carNo}");

        return TBoxService.GetHnYQCarInfo(carNo);
    }


    /// <summary>
    /// 无效
    /// </summary>
    /// <param name="carNo">vin码</param>
    /// <returns>发送状态</returns>
    [HttpGet("Invalid/{carNo}")]
    public bool Invalid(string carNo)
    {
        Log.Info($"Invalid {carNo}");
        TBoxServerMgr.Server?.StartSendLock(3);
        return TBoxServerMgr.Server != null && !TBoxServerMgr.Server.Connected;
    }
    /// <summary>
    /// 断开连接
    /// </summary>
    /// <param name="carNo">vin码</param>
    /// <returns>发送状态</returns>
    [HttpGet("disConnect/{carNo}")]
    public bool DisConnect(string carNo)
    {
        Log.Info($"DisConnect {carNo}");
        TBoxServerMgr.Server?.StartSendLock(0);
        return TBoxServerMgr.Server != null && !TBoxServerMgr.Server.Connected;
    }

    /// <summary>
    /// Reset
    /// </summary>
    /// <param name="carNo">vin码</param>
    /// <returns></returns>
    [HttpGet("reset")]
    public bool Reset()
    {
        Log.Info($"Reset ");
        TBoxServerMgr.Server?.Reset();
        return true;
    }

    /// <summary>
    /// 重启指令
    /// </summary>
    /// <returns></returns>
    [HttpGet("SendRestart")]
    public bool SendRestart()
    {
        Log.Info($"SendRestart");
        TBoxServerMgr.Server?.SendRestart(1);
        return true;
    }
}