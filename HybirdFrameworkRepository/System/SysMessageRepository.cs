using HybirdFrameworkEntity.DbModel;
using SqlSugar;


namespace HybirdFrameworkRepository.System
{
    public class sysMessageRepository : BaseRepository<sysMessage>
    {
        public sysMessageRepository(ISqlSugarClient sqlSugar) : base(sqlSugar)
        {
        }
    }
}