using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HybirdFrameworkCore.Attribute
{
    /// <summary>
    /// 常量特性
    /// </summary>
    //[SuppressSniffer]
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true, Inherited = true)]
    public class ConstAttribute : System.Attribute
    {
        public string Name { get; set; }

        public ConstAttribute(string name)
        {
            Name = name;
        }
    }
}
