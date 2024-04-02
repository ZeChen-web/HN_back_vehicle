using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HybirdFrameworkCore.Configuration
{
    /// <summary>
    /// 配置文件格式化
    /// </summary>
    public static class AppSettingsConstVars
    {
        #region 数据库================================================================================
        /// <summary>
        /// 获取数据库连接字符串
        /// </summary>
        public static readonly string DbSqlConnection = AppSettingsHelper.GetContent("ConnectionStrings", "SqlConnection");
        /// <summary>
        /// 获取数据库类型
        /// </summary>
        public static readonly string DbDbType = AppSettingsHelper.GetContent("ConnectionStrings", "DbType");

        public static readonly string ConfigId = AppSettingsHelper.GetContent("ConnectionStrings", "ConfigId");
        /// <summary>
        /// 自动更新开关
        /// </summary>
        public static readonly bool AutoUpdate = Boolean.Parse((ReadOnlySpan<char>)AppSettingsHelper.GetContent("Update", "AutoUpdate"));

        /// <summary>
        /// 版本号
        /// </summary>
        public static readonly string Version = AppSettingsHelper.GetContent("Update", "Version");

        /// <summary>
        /// 更新服务器地址
        /// </summary>

        public static readonly string Url = AppSettingsHelper.GetContent("Update", "Url");
        #endregion
    }
}
