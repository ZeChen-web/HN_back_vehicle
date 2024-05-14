using Entity.DbModel;
using SqlSugar;

namespace Repository.System
{
    public class sysDicDataRepository : BaseRepository<sysDicData>
    {
        public sysDicDataRepository(ISqlSugarClient sqlSugar) : base(sqlSugar)
        {
        }
    }
}