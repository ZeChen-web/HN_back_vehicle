using HybirdFrameworkCore.Autofac.Attribute;
using HybirdFrameworkEntity.DbModel;
using SqlSugar;


namespace HybirdFrameworkRepository.System
{
    [Scope("SingleInstance")]
    public class SysUserRepository : BaseRepository<sysUser>
    {
        public SysUserRepository(ISqlSugarClient sqlSugar) : base(sqlSugar)
        {
        }
    }
}