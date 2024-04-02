using HybirdFrameworkEntity.DbModel;
using SqlSugar;


namespace HybirdFrameworkRepository.System
{
    public class sysUserRoleRepository : BaseRepository<sysUserRole>
    {
        public sysUserRoleRepository(ISqlSugarClient sqlSugar) : base(sqlSugar)
        {
        }
    }
}