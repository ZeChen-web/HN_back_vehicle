using HybirdFrameworkEntity.DbModel;
using SqlSugar;

namespace HybirdFrameworkRepository.System
{
    public class sysDicTypeRepository : BaseRepository<sysDicType>
    {
        public sysDicTypeRepository(ISqlSugarClient sqlSugar) : base(sqlSugar)
        {
        }
    }
}