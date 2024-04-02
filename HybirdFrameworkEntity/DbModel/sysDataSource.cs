using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace HybirdFrameworkEntity.DbModel
{
    public partial class sysDataSource
    {
        public sysDataSource() { }
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int ID { get; set; }
        public string ConnectName { get; set; }
        public string Host { get; set; }
        public string DataBaseName { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
