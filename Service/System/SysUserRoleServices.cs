using Entity.DbModel;
using Repository.System;
using Repository.UnitOfWork;

namespace Service.System
{
    public class sysUserRoleServices : BaseServices<sysUserRole>
    {
        private readonly sysUserRoleRepository _dal;
        private readonly UnitOfWork _unitOfWork;

        public sysUserRoleServices(UnitOfWork unitOfWork, sysUserRoleRepository dal)
        {
            this._dal = dal;
            base.BaseDal = dal;
            _unitOfWork = unitOfWork;
        }
    }
}