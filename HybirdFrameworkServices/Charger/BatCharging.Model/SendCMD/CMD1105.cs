using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HybirdFrameworkServices
{
    public class CMD1105
    {
        #region 1
        /// <summary>
        /// 开始小时 0~24
        /// </summary>
        public byte StartHour1 { get; set; }
        /// <summary>
        /// 开始分钟 0或30
        /// </summary>
        public byte STartMin1 { get; set; }
        /// <summary>
        /// 结束小时 0~24
        /// </summary>
        public byte EndHour1 { get; set; }
        /// <summary>
        /// 结束分钟 0或30
        /// </summary>
        public byte EndMin1 { get; set; }
        /// <summary>
        /// 充电费率1 
        /// 该时段内每度电的电费，用整型值表示，要乘 0.0001才能得到真实的值（BIN）
        /// </summary>
        public uint Rate1 { get; set; }
        /// <summary>
        /// 服务费率1
        /// 该时段内每度电的电费，用整型值表示，要乘 0.0001才能得到真实的值（BIN）
        /// </summary>
        public uint reserveRate1 { get; set; }
        #endregion 1

        #region 2
        /// <summary>
        /// 开始小时 0~24
        /// </summary>
        public byte StartHour2 { get; set; }
        /// <summary>
        /// 开始分钟 0或30
        /// </summary>
        public byte STartMin2 { get; set; }
        /// <summary>
        /// 结束小时 0~24
        /// </summary>
        public byte EndHour2 { get; set; }
        /// <summary>
        /// 结束分钟 0或30
        /// </summary>
        public byte EndMin2 { get; set; }
        /// <summary>
        /// 充电费率2 
        /// 该时段内每度电的电费，用整型值表示，要乘 0.0001才能得到真实的值（BIN）
        /// </summary>
        public uint Rate2 { get; set; }
        /// <summary>
        /// 服务费率2
        /// 该时段内每度电的电费，用整型值表示，要乘 0.0001才能得到真实的值（BIN）
        /// </summary>
        public uint reserveRate2 { get; set; }
        #endregion 2

        #region 3
        /// <summary>
        /// 开始小时 0~24
        /// </summary>
        public byte StartHour3 { get; set; }
        /// <summary>
        /// 开始分钟 0或30
        /// </summary>
        public byte STartMin3 { get; set; }
        /// <summary>
        /// 结束小时 0~24
        /// </summary>
        public byte EndHour3 { get; set; }
        /// <summary>
        /// 结束分钟 0或30
        /// </summary>
        public byte EndMin3 { get; set; }
        /// <summary>
        /// 充电费率3 
        /// 该时段内每度电的电费，用整型值表示，要乘 0.0001才能得到真实的值（BIN）
        /// </summary>
        public uint Rate3 { get; set; }
        /// <summary>
        /// 服务费率3
        /// 该时段内每度电的电费，用整型值表示，要乘 0.0001才能得到真实的值（BIN）
        /// </summary>
        public uint reserveRate3 { get; set; }
        #endregion 3

        #region 4
        /// <summary>
        /// 开始小时 0~24
        /// </summary>
        public byte StartHour4 { get; set; }
        /// <summary>
        /// 开始分钟 0或30
        /// </summary>
        public byte STartMin4 { get; set; }
        /// <summary>
        /// 结束小时 0~24
        /// </summary>
        public byte EndHour4 { get; set; }
        /// <summary>
        /// 结束分钟 0或30
        /// </summary>
        public byte EndMin4 { get; set; }
        /// <summary>
        /// 充电费率4 
        /// 该时段内每度电的电费，用整型值表示，要乘 0.0001才能得到真实的值（BIN）
        /// </summary>
        public uint Rate4 { get; set; }
        /// <summary>
        /// 服务费率4
        /// 该时段内每度电的电费，用整型值表示，要乘 0.0001才能得到真实的值（BIN）
        /// </summary>
        public uint reserveRate4 { get; set; }
        #endregion 4

        #region 5
        /// <summary>
        /// 开始小时 0~24
        /// </summary>
        public byte StartHour5 { get; set; }
        /// <summary>
        /// 开始分钟 0或30
        /// </summary>
        public byte STartMin5 { get; set; }
        /// <summary>
        /// 结束小时 0~24
        /// </summary>
        public byte EndHour5 { get; set; }
        /// <summary>
        /// 结束分钟 0或30
        /// </summary>
        public byte EndMin5 { get; set; }
        /// <summary>
        /// 充电费率5 
        /// 该时段内每度电的电费，用整型值表示，要乘 0.0001才能得到真实的值（BIN）
        /// </summary>
        public uint Rate5 { get; set; }
        /// <summary>
        /// 服务费率5
        /// 该时段内每度电的电费，用整型值表示，要乘 0.0001才能得到真实的值（BIN）
        /// </summary>
        public uint reserveRate5 { get; set; }
        #endregion 5

        #region 6
        /// <summary>
        /// 开始小时 0~24
        /// </summary>
        public byte StartHour6 { get; set; }
        /// <summary>
        /// 开始分钟 0或30
        /// </summary>
        public byte STartMin6 { get; set; }
        /// <summary>
        /// 结束小时 0~24
        /// </summary>
        public byte EndHour6 { get; set; }
        /// <summary>
        /// 结束分钟 0或30
        /// </summary>
        public byte EndMin6 { get; set; }
        /// <summary>
        /// 充电费率6 
        /// 该时段内每度电的电费，用整型值表示，要乘 0.0001才能得到真实的值（BIN）
        /// </summary>
        public uint Rate6 { get; set; }
        /// <summary>
        /// 服务费率6
        /// 该时段内每度电的电费，用整型值表示，要乘 0.0001才能得到真实的值（BIN）
        /// </summary>
        public uint reserveRate6 { get; set; }
        #endregion 6

        #region 7
        /// <summary>
        /// 开始小时 0~24
        /// </summary>
        public byte StartHour7 { get; set; }
        /// <summary>
        /// 开始分钟 0或30
        /// </summary>
        public byte STartMin7 { get; set; }
        /// <summary>
        /// 结束小时 0~24
        /// </summary>
        public byte EndHour7 { get; set; }
        /// <summary>
        /// 结束分钟 0或30
        /// </summary>
        public byte EndMin7 { get; set; }
        /// <summary>
        /// 充电费率7 
        /// 该时段内每度电的电费，用整型值表示，要乘 0.0001才能得到真实的值（BIN）
        /// </summary>
        public uint Rate7 { get; set; }
        /// <summary>
        /// 服务费率7
        /// 该时段内每度电的电费，用整型值表示，要乘 0.0001才能得到真实的值（BIN）
        /// </summary>
        public uint reserveRate7 { get; set; }
        #endregion 7

        #region 8
        /// <summary>
        /// 开始小时 0~24
        /// </summary>
        public byte StartHour8 { get; set; }
        /// <summary>
        /// 开始分钟 0或30
        /// </summary>
        public byte STartMin8 { get; set; }
        /// <summary>
        /// 结束小时 0~24
        /// </summary>
        public byte EndHour8 { get; set; }
        /// <summary>
        /// 结束分钟 0或30
        /// </summary>
        public byte EndMin8 { get; set; }
        /// <summary>
        /// 充电费率8 
        /// 该时段内每度电的电费，用整型值表示，要乘 0.0001才能得到真实的值（BIN）
        /// </summary>
        public uint Rate8 { get; set; }
        /// <summary>
        /// 服务费率8
        /// 该时段内每度电的电费，用整型值表示，要乘 0.0001才能得到真实的值（BIN）
        /// </summary>
        public uint reserveRate8 { get; set; }
        #endregion 8

        #region 9
        /// <summary>
        /// 开始小时 0~24
        /// </summary>
        public byte StartHour9 { get; set; }
        /// <summary>
        /// 开始分钟 0或30
        /// </summary>
        public byte STartMin9 { get; set; }
        /// <summary>
        /// 结束小时 0~24
        /// </summary>
        public byte EndHour9 { get; set; }
        /// <summary>
        /// 结束分钟 0或30
        /// </summary>
        public byte EndMin9 { get; set; }
        /// <summary>
        /// 充电费率9 
        /// 该时段内每度电的电费，用整型值表示，要乘 0.0001才能得到真实的值（BIN）
        /// </summary>
        public uint Rate9 { get; set; }
        /// <summary>
        /// 服务费率9
        /// 该时段内每度电的电费，用整型值表示，要乘 0.0001才能得到真实的值（BIN）
        /// </summary>
        public uint reserveRate9 { get; set; }
        #endregion 9

        #region 10
        /// <summary>
        /// 开始小时 0~24
        /// </summary>
        public byte StartHour10 { get; set; }
        /// <summary>
        /// 开始分钟 0或30
        /// </summary>
        public byte STartMin10 { get; set; }
        /// <summary>
        /// 结束小时 0~24
        /// </summary>
        public byte EndHour10 { get; set; }
        /// <summary>
        /// 结束分钟 0或30
        /// </summary>
        public byte EndMin10 { get; set; }
        /// <summary>
        /// 充电费率10 
        /// 该时段内每度电的电费，用整型值表示，要乘 0.0001才能得到真实的值（BIN）
        /// </summary>
        public uint Rate10 { get; set; }
        /// <summary>
        /// 服务费率10
        /// 该时段内每度电的电费，用整型值表示，要乘 0.0001才能得到真实的值（BIN）
        /// </summary>
        public uint reserveRate10 { get; set; }
        #endregion 10

        #region 11
        /// <summary>
        /// 开始小时 0~24
        /// </summary>
        public byte StartHour11 { get; set; }
        /// <summary>
        /// 开始分钟 0或30
        /// </summary>
        public byte STartMin11 { get; set; }
        /// <summary>
        /// 结束小时 0~24
        /// </summary>
        public byte EndHour11 { get; set; }
        /// <summary>
        /// 结束分钟 0或30
        /// </summary>
        public byte EndMin11 { get; set; }
        /// <summary>
        /// 充电费率11 
        /// 该时段内每度电的电费，用整型值表示，要乘 0.0001才能得到真实的值（BIN）
        /// </summary>
        public uint Rate11 { get; set; }
        /// <summary>
        /// 服务费率11
        /// 该时段内每度电的电费，用整型值表示，要乘 0.0001才能得到真实的值（BIN）
        /// </summary>
        public uint reserveRate11 { get; set; }
        #endregion 11

        #region 12
        /// <summary>
        /// 开始小时 0~24
        /// </summary>
        public byte StartHour12 { get; set; }
        /// <summary>
        /// 开始分钟 0或30
        /// </summary>
        public byte STartMin12 { get; set; }
        /// <summary>
        /// 结束小时 0~24
        /// </summary>
        public byte EndHour12 { get; set; }
        /// <summary>
        /// 结束分钟 0或30
        /// </summary>
        public byte EndMin12 { get; set; }
        /// <summary>
        /// 充电费率12 
        /// 该时段内每度电的电费，用整型值表示，要乘 0.0001才能得到真实的值（BIN）
        /// </summary>
        public uint Rate12 { get; set; }
        /// <summary>
        /// 服务费率12
        /// 该时段内每度电的电费，用整型值表示，要乘 0.0001才能得到真实的值（BIN）
        /// </summary>
        public uint reserveRate12 { get; set; }
        #endregion 12
    }
}
