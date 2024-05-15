using SqlSugar;

namespace Entity.DbModel;

public class sysDataSource
{
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
    public int ID { get; set; }

    public string ConnectName { get; set; }
    public string Host { get; set; }
    public string DataBaseName { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
}