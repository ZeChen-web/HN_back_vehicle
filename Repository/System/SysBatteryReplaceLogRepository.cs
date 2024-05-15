using Entity.DbModel;
using SqlSugar;

namespace Repository.System;

public class SysBatteryReplaceLogRepository : BaseRepository<sysBatteryReplaceLog>
{
    public SysBatteryReplaceLogRepository(ISqlSugarClient sqlSugar) : base(sqlSugar)
    {
    }
}