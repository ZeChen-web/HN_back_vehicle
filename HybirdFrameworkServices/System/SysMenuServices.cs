using HybirdFrameworkEntity.DbModel;
using HybirdFrameworkRepository.System;
using HybirdFrameworkRepository.UnitOfWork;

namespace HybirdFrameworkServices.System
{
    public class SysMenuServices : BaseServices<sysMenu>
    {
        private readonly SysMenuRepository _dal;
        private readonly UnitOfWork _unitOfWork;

        public SysMenuServices(UnitOfWork unitOfWork, SysMenuRepository dal)
        {
            this._dal = dal;
            base.BaseDal = dal;
            _unitOfWork = unitOfWork;
        }
    }
}