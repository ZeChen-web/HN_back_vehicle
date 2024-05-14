using Entity.DbModel;
using SqlSugar;


namespace Repository.System
{
    public class sysUserRoleRepository : BaseRepository<sysUserRole>
    {
        public sysUserRoleRepository(ISqlSugarClient sqlSugar) : base(sqlSugar)
        {
        }
    }
}