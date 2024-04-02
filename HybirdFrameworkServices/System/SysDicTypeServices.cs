using HybirdFrameworkEntity.DbModel;
using HybirdFrameworkRepository.System;
using HybirdFrameworkRepository.UnitOfWork;

namespace HybirdFrameworkServices.System
{
    public class sysDicTypeServices : BaseServices<sysDicType>
    {
        private readonly sysDicTypeRepository _dal;
        private readonly UnitOfWork _unitOfWork;

        public sysDicTypeServices(UnitOfWork unitOfWork, sysDicTypeRepository dal)
        {
            this._dal = dal;
            base.BaseDal = dal;
            _unitOfWork = unitOfWork;
        }
    }
}