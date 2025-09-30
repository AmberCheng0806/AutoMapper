using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace AutoMapper.Extensions
{
    internal static class TypeExtension
    {
        public static PropertyType GetPropertyType(this Type type)
        {
            if (type.IsArray)
            {
                return PropertyType.Array;
            }

            if (type.GetInterfaces().Any(x => x.IsGenericType && x.GetGenericTypeDefinition() == typeof(IEnumerable<>))
                && type != typeof(string))
            {
                return PropertyType.Enumerable;
            }
            if (type.IsClass && type != typeof(string))
            {
                return PropertyType.Object;
            }
            if (type.IsEnum)
            {
                return PropertyType.Enum;
            }
            return PropertyType.Basic;
        }
    }
}
