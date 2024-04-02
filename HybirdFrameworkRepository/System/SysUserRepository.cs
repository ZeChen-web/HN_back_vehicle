using HybirdFrameworkEntity.DbModel;
using SqlSugar;


namespace HybirdFrameworkRepository.System
{
    public class SysUserRepository : BaseRepository<sysUser>
    {
        public SysUserRepository(ISqlSugarClient sqlSugar) : base(sqlSugar)
        {
        }
    }
}