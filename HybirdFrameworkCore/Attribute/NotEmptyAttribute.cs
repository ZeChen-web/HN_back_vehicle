using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HybirdFrameworkCore.Attribute
{
    /// <summary>
    /// 验证值类型不能0
    /// </summary>
    public class NotEmptyAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            if (value is long id)
            {
                return id != 0;
            }
            return false;
        }
    }
}
