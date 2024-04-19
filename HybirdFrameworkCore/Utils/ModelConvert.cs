using System.Collections;
using System.Reflection;
using HybirdFrameworkCore.Autofac.Attribute;

namespace HybirdFrameworkCore.Utils;

public static class ModelConvert
{
    public static readonly Type BOOLEAN = typeof(bool);
    public static readonly Type BYTE = typeof(byte);
    public static readonly Type SBYTE = typeof(sbyte);
    public static readonly Type SHORT = typeof(short);
    public static readonly Type USHORT = typeof(ushort);
    public static readonly Type INT = typeof(int);
    public static readonly Type UINT = typeof(uint);
    public static readonly Type LONG = typeof(long);
    public static readonly Type ULONG = typeof(ulong);
    public static readonly Type FLOAT = typeof(float);
    public static readonly Type DOUBLE = typeof(double);
    public static readonly Type STRING = typeof(string);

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
            int start = attribute.Start;
            int length = PropertyReadConstant.Byte == attribute.Type ? attribute.Length * 8 : attribute.Length;
            double scale = attribute.Scale;
            int round = attribute.Round;
            double offset = attribute.Offset;

            Type propertyType = field.PropertyType;

            object value = BitUtls.Bytes2Value(bytes, propertyType, start, length, scale, round, offset);
            field.SetValue(t, value, null);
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
        return BitUtls.Value2Bytes(value, scale, offset);
    }
}