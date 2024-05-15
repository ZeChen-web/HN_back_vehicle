using Entity.DbModel;
using Repository.System;
using Repository.UnitOfWork;

namespace Service.System;

public class SysMenuServices : BaseServices<sysMenu>
{
    private readonly SysMenuRepository _dal;
    private readonly UnitOfWork _unitOfWork;

    public SysMenuServices(UnitOfWork unitOfWork, SysMenuRepository dal)
    {
        _dal = dal;
        BaseDal = dal;
        _unitOfWork = unitOfWork;
    }
}