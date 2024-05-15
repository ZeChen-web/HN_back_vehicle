using Entity.DbModel;
using HybirdFrameworkCore.Autofac.Attribute;
using Repository.System;
using Repository.UnitOfWork;

namespace Service.System;

[Scope("SingleInstance")]
public class SysDataSourceServices : BaseServices<sysDataSource>
{
    private readonly SysDataSourceRepository _dal;
    private readonly UnitOfWork _unitOfWork;

    public SysDataSourceServices(UnitOfWork unitOfWork, SysDataSourceRepository dal)
    {
        _dal = dal;
        BaseDal = dal;
        _unitOfWork = unitOfWork;
    }
}