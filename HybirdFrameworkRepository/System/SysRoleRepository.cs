using HybirdFrameworkEntity.DbModel;
using SqlSugar;

namespace HybirdFrameworkRepository.System
{
    public class sysRoleRepository : BaseRepository<sysRole>
    {
        public sysRoleRepository(ISqlSugarClient sqlSugar) : base(sqlSugar)
        {
        }
    }
}