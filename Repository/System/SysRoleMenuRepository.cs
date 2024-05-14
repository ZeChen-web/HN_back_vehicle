using Entity.DbModel;
using SqlSugar;


namespace Repository.System
{
    public class sysRoleMenuRepository : BaseRepository<sysRoleMenu>
    {
        public sysRoleMenuRepository(ISqlSugarClient sqlSugar) : base(sqlSugar)
        {
        }
    }
}