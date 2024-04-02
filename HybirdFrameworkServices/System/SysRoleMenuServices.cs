using HybirdFrameworkEntity.DbModel;
using HybirdFrameworkRepository.System;
using HybirdFrameworkRepository.UnitOfWork;

namespace HybirdFrameworkServices.System
{
    public class sysRoleMenuServices : BaseServices<sysRoleMenu>
    {
        private readonly sysRoleMenuRepository _dal;
        private readonly UnitOfWork _unitOfWork;

        public sysRoleMenuServices(UnitOfWork unitOfWork, sysRoleMenuRepository dal)
        {
            this._dal = dal;
            base.BaseDal = dal;
            _unitOfWork = unitOfWork;
        }
    }
}