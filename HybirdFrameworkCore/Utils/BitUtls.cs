using System.Text;
using HybirdFrameworkCore.Const;

namespace HybirdFrameworkCore.Utils;

public static class BitUtls
{
    #region Decode Value

    /// <summary>
    /// </summary>
    /// <param name="bytes">原始字节数组</param>
    /// <param name="propertyType">字段类型：bool byte等</param>
    /// <param name="start">当前字段第一个bit所处开始位置</param>
    /// <param name="length">bit的数量</param>
    /// <param name="scale">精度</param>
    /// <param name="round">保留几位小数</param>
    /// <param name="offset">位偏移</param>
    /// <param name="unSign">对float和double 默认无符号</param>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    public static object Bytes2Value(byte[] bytes, Type propertyType, int start, int length,
        double scale, int round, double offset, bool unSign = true)
    {
        if (propertyType == BOOLEAN) return Convert.ChangeType(Byte2Bit(bytes, start, length) == 1, propertyType);

        if (propertyType == BYTE || propertyType == SBYTE)
            return
                Convert.ChangeType(Byte2Bit(bytes, start, length) * scale - offset, propertyType);

        if (propertyType == USHORT)
            return
                Convert.ChangeType(Byte2UInt16(bytes, start, length) * scale - offset, propertyType);

        if (propertyType == SHORT)
            return
                Convert.ChangeType(Byte2Int16(bytes, start, length) * scale - offset, propertyType);

        if (propertyType == INT)
            return
                Convert.ChangeType(Byte2Int32(bytes, start, length) * scale - offset, propertyType);

        if (propertyType == UINT)
            return
                Convert.ChangeType(Byte2UInt32(bytes, start, length) * scale - offset, propertyType);

        if (propertyType == FLOAT)
            return
                Convert.ChangeType(Math.Round(Byte2Float(bytes, start, length, scale, unSign) - offset, round), propertyType);

        if (propertyType == DOUBLE)
            return
                Convert.ChangeType(Math.Round(Byte2Double(bytes, start, length, scale, unSign) - offset, round),
                    propertyType);

        if (propertyType == STRING)
        {
            byte[] sub = Sub(bytes, start, length);
            return Convert.ChangeType(Encoding.ASCII.GetString(sub), propertyType);
        }

        if (propertyType == BYTEARRAY)
        {
            return Sub(bytes, start, length);
        }

        throw new ArgumentException($"参数类型{propertyType}不支持encode！");
    }

    #endregion

    #region encode value

    public static byte[] Value2Bytes<T>(T value, double scale, double offset)
    {
        if (value == null) return Array.Empty<byte>();

        var propertyType = value.GetType();

        if (propertyType == BOOLEAN) return BitConverter.GetBytes(Convert.ToBoolean(value));

        if (propertyType == BYTE || propertyType == SBYTE)
            return new[] { (byte)((Convert.ToByte(value) + offset) / scale) };

        if (propertyType == USHORT) return BitConverter.GetBytes((ushort)((Convert.ToUInt16(value) + offset) / scale));

        if (propertyType == SHORT) return BitConverter.GetBytes((short)((Convert.ToInt16(value) + offset) / scale));

        if (propertyType == INT) return BitConverter.GetBytes((int)((Convert.ToInt32(value) + offset) / scale));

        if (propertyType == UINT) return BitConverter.GetBytes((uint)((Convert.ToUInt32(value) + offset) / scale));

        if (propertyType == FLOAT) return BitConverter.GetBytes((uint)((Convert.ToSingle(value) + offset) / scale));

        if (propertyType == DOUBLE) return BitConverter.GetBytes((ulong)((Convert.ToDouble(value) + offset) / scale));

        if (propertyType == STRING)
        {
            var s = Convert.ToString(value);
            if (s != null) return Encoding.ASCII.GetBytes(s);
        }

        if (propertyType == BYTEARRAY)
        {
            var bytes = value as byte[];
            return bytes;
        }

        throw new ArgumentException($"参数类型{propertyType}不支持encode！");
    }

    #endregion

    #region Type Def

    private static readonly Type BOOLEAN = typeof(bool);
    private static readonly Type BYTE = typeof(byte);
    private static readonly Type SBYTE = typeof(sbyte);
    private static readonly Type SHORT = typeof(short);
    private static readonly Type USHORT = typeof(ushort);
    private static readonly Type INT = typeof(int);
    private static readonly Type UINT = typeof(uint);
    private static readonly Type LONG = typeof(long);
    private static readonly Type ULONG = typeof(ulong);
    private static readonly Type FLOAT = typeof(float);
    private static readonly Type DOUBLE = typeof(double);
    private static readonly Type STRING = typeof(string);
    private static readonly Type BYTEARRAY = typeof(byte[]);

    #endregion

    #region Func
    
    
    /// <summary>
    /// 按字节序反序
    /// </summary>
    /// <param name="bytes"></param>
    /// <returns></returns>
    public static byte[] ReverseByteSeq(byte[] bytes)
    {
        byte[] result = new byte [bytes.Length];
        for (int i = 0, count = bytes.Length - 1; i < count; i += 2)
        {
            result[i] = bytes[i + 1];
            result[i + 1] = bytes[i];
        }

        return result;
    }
    
    /// <summary>
    /// 按字序反序
    /// </summary>
    /// <param name="bytes"></param>
    /// <returns></returns>
    public static byte[] ReverseWordSeq(byte[] bytes)
    {
        byte[] result = new byte [bytes.Length];
        for (int i = 0, count = bytes.Length - 3; i < count; i += 4)
        {
            result[i] = bytes[i + 2];
            result[i + 1] = bytes[i+3];
            result[i + 2] = bytes[i];
            result[i + 3] = bytes[i+1];
        }

        return result;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="bytes"></param>
    /// <param name="byteSeq"></param>
    /// <param name="wordSeq"></param>
    /// <returns></returns>
    public static byte[] ProcessEnding(byte[] bytes, EndingConst.ByteSeq byteSeq, EndingConst.WordSeq wordSeq)
    {
        if (byteSeq == EndingConst.ByteSeq.BA)
        {
            bytes = ReverseByteSeq(bytes);
        }

        if (wordSeq == EndingConst.WordSeq.DC)
        {
            bytes = ReverseWordSeq(bytes);
        }

        return bytes;
    }

    public static string Bytes2BinaryString(byte[] bytes)
    {
        return string.Join(" ", bytes.Select(b => Convert.ToString(b, 2).PadLeft(8, '0')));
    }

    /// <summary>
    ///     字节数组转16进制字符串：空格分隔
    /// </summary>
    /// <param name="byteDatas"></param>
    /// <returns></returns>
    public static string BytesToHexStr(byte[] byteDatas)
    {
        var builder = new StringBuilder();
        for (var i = 0; i < byteDatas.Length; i++) builder.Append($"{byteDatas[i]:X2} ");

        return builder.ToString().Trim();
    }

    public static byte[] HexStrToBytes(string hexStr)
    {
        //以 ' ' 分割字符串，并去掉空字符
        var chars = hexStr.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        var returnBytes = new byte[chars.Length];
        //逐个字符变为16进制字节数据
        for (var i = 0; i < chars.Length; i++) returnBytes[i] = Convert.ToByte(chars[i], 16);

        return returnBytes;
    }

    #endregion

    #region Base Func

    public static byte Byte2Bit(byte[] bytes, int startBit, int length)
    {
        if (length > 8) throw new ArgumentException("length can not be greater then 8!");

        var sub = Sub(bytes, startBit, length);
        return sub[0];
    }

    public static string BytesToHexStr(byte[] bytes, int startBit, int length)
    {
        var sub = Sub(bytes, startBit, length);

        return BytesToHexStr(sub);
    }

    /// <summary>
    ///     00 00  01000000
    ///     00000000  01010000
    /// </summary>
    /// <param name="bytes"></param>
    /// <param name="startBit"></param>
    /// <param name="length"></param>
    /// <returns></returns>
    public static byte[] Sub(byte[] bytes, int startBit, int length)
    {
        var skip = startBit % 8;
        var index = startBit / 8;

        var bStart = (byte)(bytes[index] >> skip);

        var needed = length - (8 - skip);
        if (needed <= 0)
        {
            bStart = (byte)(bStart << (-needed + skip));
            bStart = (byte)(bStart >> (-needed + skip));
            return new[] { bStart };
        }

        var needRemain = needed % 8;
        var needCount = needRemain == 0 ? needed / 8 : needed / 8 + 1;
        var list = new List<byte>(needCount);

        for (var i = 1; i <= needCount; i++)
        {
            var b = bytes[index + i];
            list.Add((byte)(((b & ((1 << needRemain) - 1)) << (8 - skip)) | bStart));
            bStart = (byte)(b >> skip);
        }

        list.Add(bStart);

        return list.ToArray();
    }

    public static float Byte2Float(byte[] bytes, int startBit, int length, double factor, bool unSign)
    {
        if (length < 17)
        {
            int d =unSign ? Byte2UInt16(bytes, startBit, length) : Byte2Int16(bytes, startBit, length);
            return (float)(d * factor);
        }
        else
        {
            Int64 d = unSign ? Byte2UInt32(bytes, startBit, length) :  Byte2Int32(bytes, startBit, length) ;
            return (float)(d * factor);
        }
    }

    public static double Byte2Double(byte[] bytes, int startBit, int length, double factor, bool unSign)
    {
        Int64 d = unSign ? Byte2UInt32(bytes, startBit, length) :  Byte2Int32(bytes, startBit, length);
        return (float)(d * factor);
    }

    public static ushort Byte2UInt16(byte[] bytes, int startBit, int length)
    {

        var sub = Sub(bytes, startBit, length);
        if (sub.Length == 1)
        {
            return Convert.ToUInt16(sub[0]);
        }
        return BitConverter.ToUInt16(sub, 0);
    }

    public static short Byte2Int16(byte[] bytes, int startBit, int length)
    {

        var sub = Sub(bytes, startBit, length);
        if (sub.Length == 1)
        {
            return Convert.ToInt16(sub[0]);
        }
        return BitConverter.ToInt16(sub, 0);
    }

    public static uint Byte2UInt32(byte[] bytes, int startBit, int length)
    {
        if (length < 17 || length > 32)
            throw new ArgumentException("length should be less then 32 and greater then 17");

        var sub = Sub(bytes, startBit, length);
        if (sub.Length < 4) sub = new[] { sub[0], sub[1], sub[2], (byte)0 };

        return BitConverter.ToUInt32(sub, 0);
    }

    public static int Byte2Int32(byte[] bytes, int startBit, int length)
    {
        if (length < 17 || length > 32)
            throw new ArgumentException("length should be less then 32 and greater then 17");

        var sub = Sub(bytes, startBit, length);
        if (sub.Length < 4) sub = new[] { sub[0], sub[1], sub[2], (byte)0 };

        return BitConverter.ToInt32(sub, 0);
    }

    #endregion
}