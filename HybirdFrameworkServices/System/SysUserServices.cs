using HybirdFrameworkEntity.DbModel;
using HybirdFrameworkRepository.System;
using HybirdFrameworkRepository.UnitOfWork;

namespace HybirdFrameworkServices.System
{
    public class SysUserServices : BaseServices<sysUser>
    {
        private readonly SysUserRepository _dal;
        private readonly UnitOfWork _unitOfWork;

        public SysUserServices(UnitOfWork unitOfWork, SysUserRepository dal)
        {
            this._dal = dal;
            base.BaseDal = dal;
            _unitOfWork = unitOfWork;
        }
    }
}