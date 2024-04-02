using HybirdFrameworkEntity.DbModel;
using HybirdFrameworkRepository.System;
using HybirdFrameworkRepository.UnitOfWork;

namespace HybirdFrameworkServices.System
{
    public class sysRoleServices : BaseServices<sysRole>
    {
        private readonly sysRoleRepository _dal;
        private readonly UnitOfWork _unitOfWork;

        public sysRoleServices(UnitOfWork unitOfWork, sysRoleRepository dal)
        {
            this._dal = dal;
            base.BaseDal = dal;
            _unitOfWork = unitOfWork;
        }
    }
}