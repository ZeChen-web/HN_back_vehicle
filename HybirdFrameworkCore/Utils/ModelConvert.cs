using System.Collections;
using System.Reflection;
using System.Text;
using HybirdFrameworkCore.Autofac.Attribute;

namespace HybirdFrameworkCore.Utils;

public static class ModelConvert
{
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

    public static T Declode<T>(byte[] bytes) where T : class, new()
    {
        T t = new T();

        Type type = t.GetType();
        PropertyInfo[] fields = type.GetProperties();
        foreach (var field in fields)
        {
            SetPropertyValue(t, field, bytes);
        }

        return t;
    }

    private static void SetPropertyValue<T>(T t, PropertyInfo field, byte[] bytes)
    {
        PropertyAttribute? attribute = field.GetCustomAttribute<PropertyAttribute>();
        if (attribute != null)
        {
            double scale = attribute.Scale;
            int length = PropertyReadConstant.Byte == attribute.Type ? attribute.Length * 8 : attribute.Length;
            int start = attribute.Start;
            double offset = attribute.Offset;

            Type propertyType = field.PropertyType;

            if (propertyType == BOOLEAN)
            {
                field.SetValue(t,
                    Convert.ChangeType(BitUtls.Byte2Bit(bytes, start, length) == 1, propertyType), null);
            }

            else if (propertyType == BYTE || propertyType == SBYTE)
            {
                field.SetValue(t,
                    Convert.ChangeType(BitUtls.Byte2Bit(bytes, start, length) * scale - offset, propertyType), null);
            }
            else if (propertyType == USHORT)
            {
                field.SetValue(t,
                    Convert.ChangeType(BitUtls.Byte2UInt16(bytes, start, length) * scale - offset, propertyType), null);
            }
            else if (propertyType == SHORT)
            {
                field.SetValue(t,
                    Convert.ChangeType(BitUtls.Byte2Int16(bytes, start, length) * scale - offset, propertyType), null);
            }
            else if (propertyType == INT)
            {
                field.SetValue(t,
                    Convert.ChangeType(BitUtls.Byte2Int32(bytes, start, length) * scale - offset, propertyType), null);
            }
            else if (propertyType == UINT)
            {
                field.SetValue(t,
                    Convert.ChangeType(BitUtls.Byte2UInt32(bytes, start, length) * scale - offset, propertyType), null);
            }
            else if (propertyType == FLOAT)
            {
                field.SetValue(t,
                    Convert.ChangeType(
                        Math.Round(BitUtls.Byte2Float(bytes, start, length, scale) - offset, attribute.Round),
                        propertyType), null);
            }
            else if (propertyType == DOUBLE)
            {
                field.SetValue(t,
                    Convert.ChangeType(
                        Math.Round(BitUtls.Byte2Double(bytes, start, length, scale) - offset, attribute.Round),
                        propertyType), null);
            }
            else if (propertyType == STRING)
            {
                field.SetValue(t, Convert.ChangeType(BitUtls.BytesToHexStr(bytes, start, length), propertyType), null);
            }
        }
    }

    public static byte[] Encode<T>(T t) where T : class, new()
    {
        Type type = t.GetType();
        PropertyInfo[] fields = type.GetProperties();
        Dictionary<PropertyAttribute, PropertyInfo> dictionary = new Dictionary<PropertyAttribute, PropertyInfo>();

        int start = 0;
        int length = 0;
        foreach (var field in fields)
        {
            PropertyAttribute? attribute = field.GetCustomAttribute<PropertyAttribute>();
            if (attribute != null)
            {
                if (start <= attribute.Start)
                {
                    start = attribute.Start;
                    length = PropertyReadConstant.Byte == attribute.Type ? attribute.Length * 8 : attribute.Length;
                }

                dictionary.Add(attribute, field);
            }
        }

        int maxLength = start + length;
        BitArray bitArray = new BitArray(maxLength);
        byte[] result = new Byte[maxLength % 8 == 0 ? maxLength / 8 : maxLength / 8 + 1];

        PropertyAttribute[] attributes = dictionary.Keys.ToArray();

        foreach (PropertyAttribute attribute in attributes)
        {
            PropertyInfo field = dictionary[attribute];
            byte[] value = GetPropertyValue(t, field, attribute);
            start = attribute.Start;
            length = PropertyReadConstant.Byte == attribute.Type ? attribute.Length * 8 : attribute.Length;
            length = length > value.Length * 8 ? value.Length * 8 : length;

            for (int i = 0; i < length; i++)
            {
                bitArray[start + i] = (value[i / 8] & (1 << i % 8)) > 0;
            }
        }

        bitArray.CopyTo(result, 0);
        return result;
    }

    private static byte[] GetPropertyValue<T>(T t, PropertyInfo field, PropertyAttribute attribute)
    {
        double offset = attribute.Offset;
        double scale = attribute.Scale;
        Type propertyType = field.PropertyType;
        object? value = field.GetValue(t);
        if (value == null)
        {
            return Array.Empty<byte>();
        }

        if (propertyType == BOOLEAN)
        {
            return BitConverter.GetBytes((bool)value);
        }

        if (propertyType == BYTE || propertyType == SBYTE)
        {
            return new[] { (byte)(((byte)value + offset) / scale) };
        }

        if (propertyType == USHORT)
        {
            return BitConverter.GetBytes((ushort)(((ushort)value + offset) / scale));
        }

        if (propertyType == SHORT)
        {
            return BitConverter.GetBytes((short)(((short)value + offset) / scale));
        }

        if (propertyType == INT)
        {
            return BitConverter.GetBytes((int)(((int)value + offset) / scale));
        }

        if (propertyType == UINT)
        {
            return BitConverter.GetBytes((uint)(((uint)value + offset) / scale));
        }

        if (propertyType == FLOAT)
        {
            return BitConverter.GetBytes((uint)(((float)value + offset) / scale));
        }

        if (propertyType == DOUBLE)
        {
            return BitConverter.GetBytes((UInt64)(((double)value + offset) / scale));
        }

        if (propertyType == STRING)
        {
            return Encoding.ASCII.GetBytes((string)value);
        }

        throw new ArgumentException($"参数类型{propertyType}不支持encode！");
    }
}