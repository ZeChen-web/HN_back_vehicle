namespace HybirdFrameworkCore.Const;

/// <summary>
/// 大小端常量，c#默认小端 DCBA
/// </summary>
public class EndingConst
{
    /// <summary>
    /// 字节序,C# 默认BA
    /// </summary>
    public enum ByteSeq
    {
        /// <summary>
        /// 
        /// </summary>
        AB,

        /// <summary>
        /// 
        /// </summary>
        BA
    }

    /// <summary>
    /// 字序 c# 默认DC
    /// </summary>
    public enum WordSeq
    {
        /// <summary>
        /// 
        /// </summary>
        CD,

        /// <summary>
        /// 
        /// </summary>
        DC
    }
}