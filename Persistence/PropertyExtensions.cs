using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Persistence
{
    public static class PropertyExtensions
    {
        public static string GetDisplayName<T, TProperty>(this T obj, Expression<Func<T, TProperty>> propertyExpression)
        {
            if (propertyExpression.Body is not MemberExpression memberExpression)
            {
                throw new ArgumentException("Expression must be a property access.", nameof(propertyExpression));
            }

            var propertyName = memberExpression.Member.Name;

            var property = obj.GetType().GetProperty(propertyName);

            if (property == null)
            {
                throw new ArgumentException($"Property '{propertyName}' not found on type '{obj.GetType().FullName}'.");
            }

            var displayNameAttribute = property.GetCustomAttributes(typeof(DisplayNameAttribute), true).Cast<DisplayNameAttribute>().FirstOrDefault();

            return displayNameAttribute?.DisplayName ?? propertyName;
        }

        public static string GetDescription(this Enum value)
        {
            var field = value.GetType().GetField(value.ToString());
            var attribute = field.GetCustomAttribute<DescriptionAttribute>();

            return attribute?.Description ?? value.ToString();
        }

        public static int GetCategory(this Enum value)
        {
            var field = value.GetType().GetField(value.ToString());
            var attribute = field.GetCustomAttribute<CategoryAttribute>();

            return int.Parse(attribute?.Category ?? value.ToString());
        }
    }
}


