using Entity.DbModel;
using SqlSugar;

namespace Repository.System
{
    public class sysDicTypeRepository : BaseRepository<sysDicType>
    {
        public sysDicTypeRepository(ISqlSugarClient sqlSugar) : base(sqlSugar)
        {
        }
    }
}