using HybirdFrameworkEntity.DbModel;
using HybirdFrameworkRepository.System;
using HybirdFrameworkRepository.UnitOfWork;

namespace HybirdFrameworkServices.System
{
    public class sysMessageServices : BaseServices<sysMessage>
    {
        private readonly sysMessageRepository _dal;
        private readonly UnitOfWork _unitOfWork;

        public sysMessageServices(UnitOfWork unitOfWork, sysMessageRepository dal)
        {
            this._dal = dal;
            base.BaseDal = dal;
            _unitOfWork = unitOfWork;
        }
    }
}