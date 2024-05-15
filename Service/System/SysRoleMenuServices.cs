using Entity.DbModel;
using Repository.System;
using Repository.UnitOfWork;

namespace Service.System;

public class sysRoleMenuServices : BaseServices<sysRoleMenu>
{
    private readonly sysRoleMenuRepository _dal;
    private readonly UnitOfWork _unitOfWork;

    public sysRoleMenuServices(UnitOfWork unitOfWork, sysRoleMenuRepository dal)
    {
        _dal = dal;
        BaseDal = dal;
        _unitOfWork = unitOfWork;
    }
}