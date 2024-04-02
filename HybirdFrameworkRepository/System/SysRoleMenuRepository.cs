using HybirdFrameworkEntity.DbModel;
using SqlSugar;


namespace HybirdFrameworkRepository.System
{
    public class sysRoleMenuRepository : BaseRepository<sysRoleMenu>
    {
        public sysRoleMenuRepository(ISqlSugarClient sqlSugar) : base(sqlSugar)
        {
        }
    }
}