using Entity.DbModel;
using SqlSugar;


namespace Repository.System
{
    public class sysMessageRepository : BaseRepository<sysMessage>
    {
        public sysMessageRepository(ISqlSugarClient sqlSugar) : base(sqlSugar)
        {
        }
    }
}