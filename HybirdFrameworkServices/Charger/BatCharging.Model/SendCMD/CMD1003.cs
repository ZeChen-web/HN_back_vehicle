using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HybirdFrameworkServices
{
    public class CMD1003
    {
        /// <summary>
        /// 文件名(小于128byte)  128
        /// asicc 码，不需要带结束符’\0
        /// </summary>
        public string Filename { get; set; }
    }
}
