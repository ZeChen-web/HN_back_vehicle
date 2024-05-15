using Entity.DbModel;
using HybirdFrameworkCore.Autofac.Attribute;
using SqlSugar;

namespace Repository.System;

[Scope("SingleInstance")]
public class SysUserRepository : BaseRepository<sysUser>
{
    public SysUserRepository(ISqlSugarClient sqlSugar) : base(sqlSugar)
    {
    }
}