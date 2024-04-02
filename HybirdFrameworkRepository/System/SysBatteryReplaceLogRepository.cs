using HybirdFrameworkEntity.DbModel;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HybirdFrameworkRepository.System
{
    public class SysBatteryReplaceLogRepository : BaseRepository<sysBatteryReplaceLog>
    {
        public SysBatteryReplaceLogRepository(ISqlSugarClient sqlSugar) : base(sqlSugar)
        {
        }
    }
}
