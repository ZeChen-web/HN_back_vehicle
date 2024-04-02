using HybirdFrameworkEntity.DbModel;
using SqlSugar;

namespace HybirdFrameworkRepository.System
{
    public class SysDataSourceRepository : BaseRepository<sysDataSource>
    {
        public SysDataSourceRepository(ISqlSugarClient sqlSugar) : base(sqlSugar)
        {
        }
    }
}