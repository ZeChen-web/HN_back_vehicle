using HybirdFrameworkEntity.DbModel;
using SqlSugar;

namespace HybirdFrameworkRepository.System
{
    public class SysMenuRepository : BaseRepository<sysMenu>
    {
        public SysMenuRepository(ISqlSugarClient sqlSugar) : base(sqlSugar)
        {
        }
    }
}