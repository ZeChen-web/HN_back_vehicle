using System.Collections;
using System.Reflection;
using HybirdFrameworkCore.Autofac.Attribute;

namespace HybirdFrameworkCore.Utils;

public static class ModelConvert
{
    public static T Decode<T>(byte[] bytes) where T : class, new()
    {
        var t = new T();

        var type = t.GetType();
        var fields = type.GetProperties();
        foreach (var field in fields) SetPropertyValue(t, field, bytes);

        return t;
    }

    private static void SetPropertyValue<T>(T t, PropertyInfo field, byte[] bytes)
    {
        var attribute = field.GetCustomAttribute<PropertyAttribute>();
        if (attribute != null)
        {
            var start = attribute.Start;
            var length = PropertyReadConstant.Byte == attribute.Type ? attribute.Length * 8 : attribute.Length;
            var scale = attribute.Scale;
            var round = attribute.Round;
            var offset = attribute.Offset;

            var propertyType = field.PropertyType;

            var value = BitUtls.Bytes2Value(bytes, propertyType, start, length, scale, round, offset);
            field.SetValue(t, value, null);
        }
    }

    public static byte[] Encode<T>(T t) where T : class, new()
    {
        var type = t.GetType();
        var fields = type.GetProperties();
        var dictionary = new Dictionary<PropertyAttribute, PropertyInfo>();

        var start = 0;
        var length = 0;
        foreach (var field in fields)
        {
            var attribute = field.GetCustomAttribute<PropertyAttribute>();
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

        var maxLength = start + length;
        var bitArray = new BitArray(maxLength);
        var result = new byte[maxLength % 8 == 0 ? maxLength / 8 : maxLength / 8 + 1];

        var attributes = dictionary.Keys.ToArray();

        foreach (var attribute in attributes)
        {
            var field = dictionary[attribute];
            var value = GetPropertyValue(t, field, attribute);
            start = attribute.Start;
            length = PropertyReadConstant.Byte == attribute.Type ? attribute.Length * 8 : attribute.Length;
            length = length > value.Length * 8 ? value.Length * 8 : length;

            for (var i = 0; i < length; i++) bitArray[start + i] = (value[i / 8] & (1 << (i % 8))) > 0;
        }

        bitArray.CopyTo(result, 0);
        return result;
    }

    private static byte[] GetPropertyValue<T>(T t, PropertyInfo field, PropertyAttribute attribute)
    {
        var offset = attribute.Offset;
        var scale = attribute.Scale;

        var value = field.GetValue(t);
        return BitUtls.Value2Bytes(value, scale, offset);
    }
}