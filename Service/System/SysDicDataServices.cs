using Entity.DbModel;
using Repository.System;
using Repository.UnitOfWork;

namespace Service.System;

public class sysDicDataServices : BaseServices<sysDicData>
{
    private readonly sysDicDataRepository _dal;
    private readonly UnitOfWork _unitOfWork;

    public sysDicDataServices(UnitOfWork unitOfWork, sysDicDataRepository dal)
    {
        _dal = dal;
        BaseDal = dal;
        _unitOfWork = unitOfWork;
    }
}