using System;
using System.ComponentModel;
using System.Reflection;

public static class EnumExtensions
{
    public static string GetDescription(this Enum value)
    {
        var field = value.GetType().GetField(value.ToString());
        var attribute = field?.GetCustomAttribute<DescriptionAttribute>();

        return attribute?.Description ?? value.ToString();
    }

    public static TEnum FromDescription<TEnum>(this string description)
        where TEnum : struct, Enum
    {
        foreach (var field in typeof(TEnum).GetFields())
        {
            var attribute = Attribute.GetCustomAttribute(
                field,
                typeof(DescriptionAttribute)
            ) as DescriptionAttribute;

            if (attribute?.Description == description)
                return (TEnum)field.GetValue(null)!;
        }

        throw new ArgumentException(
            $"'{description}' no es un valor válido para {typeof(TEnum).Name}"
        );
    }    
}
