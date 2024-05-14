using Entity.DbModel;
using SqlSugar;

namespace Repository.System
{
    public class SysDataSourceRepository : BaseRepository<sysDataSource>
    {
        public SysDataSourceRepository(ISqlSugarClient sqlSugar) : base(sqlSugar)
        {
        }
    }
}