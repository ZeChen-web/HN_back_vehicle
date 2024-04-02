using HybirdFrameworkEntity.DbModel;
using HybirdFrameworkRepository.System;
using HybirdFrameworkRepository.UnitOfWork;

namespace HybirdFrameworkServices.System
{
    public class sysDicDataServices : BaseServices<sysDicData>
    {
        private readonly sysDicDataRepository _dal;
        private readonly UnitOfWork _unitOfWork;

        public sysDicDataServices(UnitOfWork unitOfWork, sysDicDataRepository dal)
        {
            this._dal = dal;
            base.BaseDal = dal;
            _unitOfWork = unitOfWork;
        }
    }
}