using Entity.DbModel;
using SqlSugar;

namespace Repository.System
{
    public class sysRoleRepository : BaseRepository<sysRole>
    {
        public sysRoleRepository(ISqlSugarClient sqlSugar) : base(sqlSugar)
        {
        }
    }
}