using HybirdFrameworkEntity.DbModel;
using SqlSugar;

namespace HybirdFrameworkRepository.System
{
    public class sysDicDataRepository : BaseRepository<sysDicData>
    {
        public sysDicDataRepository(ISqlSugarClient sqlSugar) : base(sqlSugar)
        {
        }
    }
}