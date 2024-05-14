using Entity.DbModel;
using SqlSugar;

namespace Repository.System
{
    public class SysMenuRepository : BaseRepository<sysMenu>
    {
        public SysMenuRepository(ISqlSugarClient sqlSugar) : base(sqlSugar)
        {
        }
    }
}