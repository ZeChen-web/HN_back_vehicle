using System.Reflection;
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

    public static T Decode<T>(byte[] bytes) where T : class, new()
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
                    Convert.ChangeType(BitUtls.Byte2Float(bytes, start, length, scale) - offset, propertyType), null);
            }
            else if (propertyType == DOUBLE)
            {
                field.SetValue(t,
                    Convert.ChangeType(BitUtls.Byte2Double(bytes, start, length, scale) - offset, propertyType), null);
            }
            else if (propertyType == STRING)
            {
                field.SetValue(t, Convert.ChangeType(BitUtls.BytesToHexStr(bytes, start, length), propertyType), null);
            }
        }
    }

    public static byte[] Encode<T>(T t) where T : class, new()
    {
        List<byte> list = new List<byte>();
        Type type = t.GetType();
        PropertyInfo[] fields = type.GetProperties();
        Dictionary<PropertyAttribute, PropertyInfo> dictionary = new Dictionary<PropertyAttribute, PropertyInfo>();
        foreach (var field in fields)
        {
            PropertyAttribute? attribute = field.GetCustomAttribute<PropertyAttribute>();
            if (attribute != null)
            {
                dictionary.Add(attribute, field);
            }
        }

        PropertyAttribute[] attributes = dictionary.Keys.ToArray();
        Array.Sort(attributes, (a, b) => a.Start.CompareTo(b.Start));

        return list.ToArray();
    }

    private static byte[] GetPropertyValue()
    {
        return new byte[]{0};
    }
}